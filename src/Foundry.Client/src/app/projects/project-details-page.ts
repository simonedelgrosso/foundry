import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FaIconComponent } from '@fortawesome/angular-fontawesome';
import { faArrowLeft } from '@fortawesome/free-solid-svg-icons';
import {
  Subject,
  catchError,
  distinctUntilChanged,
  filter,
  map,
  of,
  startWith,
  switchMap,
  takeUntil,
} from 'rxjs';
import { ProjectDto } from './project-contracts';
import { ProjectsApi } from './projects-api';
import { PROJECTS_HOME } from './projects-home';
import { ProjectDialog } from './project-dialog';
import { ProjectWorkItems } from './work-items/project-work-items';

type DetailsState =
  | { kind: 'loading' }
  | { kind: 'loaded'; project: ProjectDto }
  | { kind: 'invalid-id' }
  | { kind: 'not-found' }
  | { kind: 'error' };

const loading: DetailsState = { kind: 'loading' };

function parseProjectId(value: string | null): number | null {
  if (!value || /[^0-9]/.test(value)) {
    return null;
  }

  const id = Number(value);
  return id >= 1 && id <= 2_147_483_647 ? id : null;
}

@Component({
  selector: 'app-project-details-page',
  imports: [RouterLink, FaIconComponent, ProjectDialog, ProjectWorkItems],
  templateUrl: './project-details-page.html',
  styleUrl: './project-details-page.scss',
})
export class ProjectDetailsPage {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly api = inject(ProjectsApi);
  private readonly destroyRef = inject(DestroyRef);
  private readonly detailUpdates = new Subject<ProjectDto | undefined>();

  protected readonly projectsHome = inject(PROJECTS_HOME);
  protected readonly arrowLeft = faArrowLeft;
  protected readonly changingArchiveState = signal(false);
  protected readonly deletingProject = signal(false);
  protected readonly actionFeedback = signal<{ text: string; error: boolean } | null>(null);

  protected readonly details = toSignal(
    this.route.paramMap.pipe(
      map((params) => params.get('id')),
      distinctUntilChanged(),
      switchMap((value) => {
        this.changingArchiveState.set(false);
        this.deletingProject.set(false);
        this.actionFeedback.set(null);
        const id = parseProjectId(value);
        if (id === null) {
          return of<DetailsState>({ kind: 'invalid-id' });
        }

        return this.detailUpdates.pipe(
          startWith(undefined),
          filter((project) => project === undefined || project.id === id),
          switchMap((project) => {
            if (project) {
              return of<DetailsState>({ kind: 'loaded', project });
            }

            return this.api.getById(id).pipe(
              map((project): DetailsState => ({ kind: 'loaded', project })),
              catchError((error: HttpErrorResponse) =>
                of<DetailsState>({ kind: error.status === 404 ? 'not-found' : 'error' }),
              ),
              startWith(loading),
            );
          }),
        );
      }),
    ),
    { initialValue: loading },
  );

  protected retry(): void {
    this.detailUpdates.next(undefined);
  }

  protected projectSaved(project: ProjectDto): void {
    this.detailUpdates.next(project);
  }

  protected refreshAfterEdit(backLink: HTMLAnchorElement): void {
    backLink.focus();
    this.retry();
  }

  protected refreshAfterWorkItemConflict(backLink: HTMLAnchorElement): void {
    this.actionFeedback.set({
      text: 'The project status changed. Review the current status before trying again.',
      error: true,
    });
    backLink.focus();
    this.retry();
  }

  protected confirmArchive(
    project: ProjectDto,
    dialog: HTMLDialogElement,
    backLink: HTMLAnchorElement,
  ): void {
    dialog.close();
    this.changeArchiveState(project, backLink);
  }

  protected changeArchiveState(project: ProjectDto, backLink: HTMLAnchorElement): void {
    if (this.changingArchiveState() || this.deletingProject()) {
      return;
    }

    const restoring = project.isArchived;
    const request = restoring ? this.api.restore(project.id) : this.api.archive(project.id);
    const routeId = this.route.snapshot.paramMap.get('id');
    this.actionFeedback.set(null);
    this.changingArchiveState.set(true);

    request
      .pipe(
        takeUntil(
          this.route.paramMap.pipe(filter((params) => params.get('id') !== routeId)),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.changingArchiveState.set(false);
          this.actionFeedback.set({
            text: restoring ? 'Project restored.' : 'Project archived.',
            error: false,
          });
          backLink.focus();
          this.retry();
        },
        error: (error: HttpErrorResponse) => {
          this.changingArchiveState.set(false);
          if (error.status === 404 || error.status === 409) {
            if (error.status === 409) {
              this.actionFeedback.set({
                text: 'The project status changed. Review the current status before trying again.',
                error: true,
              });
            }
            backLink.focus();
            this.retry();
            return;
          }

          this.actionFeedback.set({
            text: restoring ? 'Could not restore the project.' : 'Could not archive the project.',
            error: true,
          });
        },
      });
  }

  protected confirmDelete(
    project: ProjectDto,
    dialog: HTMLDialogElement,
    backLink: HTMLAnchorElement,
  ): void {
    if (!project.isArchived || !dialog.open || this.deletingProject() || this.changingArchiveState()) {
      return;
    }

    dialog.close();
    backLink.focus();
    const routeId = this.route.snapshot.paramMap.get('id');
    this.actionFeedback.set(null);
    this.deletingProject.set(true);

    this.api
      .delete(project.id)
      .pipe(
        takeUntil(this.route.paramMap.pipe(filter((params) => params.get('id') !== routeId))),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          void this.router.navigateByUrl(this.projectsHome, { replaceUrl: true, info: 'project-deleted' });
        },
        error: (error: HttpErrorResponse) => {
          this.deletingProject.set(false);
          if (error.status === 404) {
            this.retry();
            return;
          }
          if (error.status === 409) {
            this.actionFeedback.set({
              text: 'The project status changed. Review the current status before trying again.',
              error: true,
            });
            this.retry();
            return;
          }
          this.actionFeedback.set({ text: 'Could not delete the project.', error: true });
        },
      });
  }
}
