import { Component, ElementRef, afterNextRender, inject, signal, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { Subject, catchError, map, of, startWith, switchMap } from 'rxjs';
import { ProjectDialog } from './project-dialog';
import { ProjectDto, ProjectStatusFilter, projectStatusFilters } from './project-contracts';
import { ProjectsApi } from './projects-api';
import { PROJECTS_HOME } from './projects-home';

type ListState =
  { kind: 'loading' } | { kind: 'loaded'; projects: ProjectDto[] } | { kind: 'error' };

const loading: ListState = { kind: 'loading' };

@Component({
  selector: 'app-projects-page',
  imports: [ProjectDialog, RouterLink],
  templateUrl: './projects-page.html',
  styleUrl: './projects-page.scss',
})
export class ProjectsPage {
  private readonly api = inject(ProjectsApi);
  private readonly dialog = viewChild.required(ProjectDialog);
  private readonly heading = viewChild.required<ElementRef<HTMLHeadingElement>>('pageHeading');
  private readonly requests = new Subject<ProjectStatusFilter>();

  protected readonly projectsHome = inject(PROJECTS_HOME);
  protected readonly filters = projectStatusFilters;
  protected readonly status = signal<ProjectStatusFilter>('All');
  protected readonly createdProject = signal<ProjectDto | null>(null);
  protected readonly projectDeleted = signal(false);
  protected readonly list = toSignal(
    this.requests.pipe(
      startWith(this.status()),
      switchMap((status) =>
        this.api.list(status).pipe(
          map((projects): ListState => ({ kind: 'loaded', projects })),
          catchError(() => of<ListState>({ kind: 'error' })),
          startWith(loading),
        ),
      ),
    ),
    { initialValue: loading },
  );

  constructor() {
    if (inject(Router).currentNavigation()?.extras.info === 'project-deleted') {
      afterNextRender(() => {
        this.heading().nativeElement.focus();
        this.projectDeleted.set(true);
      });
    }
  }

  protected selectStatus(status: ProjectStatusFilter): void {
    if (status === this.status()) {
      return;
    }
    this.status.set(status);
    this.refresh();
  }

  protected refresh(): void {
    this.requests.next(this.status());
  }

  protected openDialog(trigger: HTMLButtonElement): void {
    this.createdProject.set(null);
    this.projectDeleted.set(false);
    this.dialog().open(trigger);
  }

  protected projectCreated(project: ProjectDto): void {
    this.createdProject.set(project);
    if (this.status() === 'Archived') {
      this.status.set('Active');
    }
    this.refresh();
  }
}
