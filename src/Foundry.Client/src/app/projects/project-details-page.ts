import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FaIconComponent } from '@fortawesome/angular-fontawesome';
import { faArrowLeft } from '@fortawesome/free-solid-svg-icons';
import { Subject, catchError, distinctUntilChanged, map, of, startWith, switchMap } from 'rxjs';
import { ProjectDto } from './project-contracts';
import { ProjectsApi } from './projects-api';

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
  imports: [RouterLink, FaIconComponent],
  templateUrl: './project-details-page.html',
  styleUrl: './project-details-page.scss',
})
export class ProjectDetailsPage {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(ProjectsApi);
  private readonly retries = new Subject<void>();

  protected readonly arrowLeft = faArrowLeft;

  protected readonly details = toSignal(
    this.route.paramMap.pipe(
      map((params) => params.get('id')),
      distinctUntilChanged(),
      switchMap((value) => {
        const id = parseProjectId(value);
        if (id === null) {
          return of<DetailsState>({ kind: 'invalid-id' });
        }

        return this.retries.pipe(
          startWith(undefined),
          switchMap(() =>
            this.api.getById(id).pipe(
              map((project): DetailsState => ({ kind: 'loaded', project })),
              catchError((error: HttpErrorResponse) =>
                of<DetailsState>({ kind: error.status === 404 ? 'not-found' : 'error' }),
              ),
              startWith(loading),
            ),
          ),
        );
      }),
    ),
    { initialValue: loading },
  );

  protected retry(): void {
    this.retries.next();
  }
}
