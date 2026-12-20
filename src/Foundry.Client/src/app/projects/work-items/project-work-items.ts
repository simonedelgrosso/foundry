import { HttpErrorResponse } from '@angular/common/http';
import {
  Component,
  DestroyRef,
  ElementRef,
  computed,
  inject,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed, toObservable, toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { FaIconComponent } from '@fortawesome/angular-fontawesome';
import { faFilterCircleXmark } from '@fortawesome/free-solid-svg-icons';
import { Subject, catchError, forkJoin, map, of, startWith, switchMap } from 'rxjs';
import { ProjectDto } from '../project-contracts';
import {
  WorkItemDto,
  WorkItemPriority,
  WorkItemStatus,
  WorkItemType,
  workItemPriorities,
  workItemStatuses,
  workItemStatusLabels,
  workItemTypes,
} from './work-item-contracts';
import { WorkItemsApi } from './work-items-api';

type ListState =
  | { kind: 'loading' }
  | { kind: 'loaded'; items: WorkItemDto[]; total: number }
  | { kind: 'error'; projectNotFound: boolean };

const loading: ListState = { kind: 'loading' };

@Component({
  selector: 'app-project-work-items',
  imports: [ReactiveFormsModule, FaIconComponent],
  templateUrl: './project-work-items.html',
  styleUrls: ['../project-dialog.scss', './project-work-items.scss'],
})
export class ProjectWorkItems {
  readonly project = input.required<ProjectDto>();
  readonly changingProject = input(false);
  readonly projectConflict = output<void>();

  private readonly api = inject(WorkItemsApi);
  private readonly destroyRef = inject(DestroyRef);
  private readonly reload = new Subject<void>();
  private readonly editDialog = viewChild.required<ElementRef<HTMLDialogElement>>('editDialog');
  private readonly deleteDialog = viewChild.required<ElementRef<HTMLDialogElement>>('deleteDialog');
  private readonly heading = viewChild.required<ElementRef<HTMLHeadingElement>>('heading');

  private trigger: HTMLButtonElement | null = null;
  private projectIdAtOpen: number | null = null;

  protected readonly types = workItemTypes;
  protected readonly statuses = workItemStatuses;
  protected readonly priorities = workItemPriorities;
  protected readonly statusLabels = workItemStatusLabels;
  protected readonly maxTitleLength = 255;
  protected readonly resetIcon = faFilterCircleXmark;

  protected readonly statusFilter = signal<WorkItemStatus | ''>('');
  protected readonly priorityFilter = signal<WorkItemPriority | ''>('');
  protected readonly typeFilter = signal<WorkItemType | ''>('');
  protected readonly hasActiveFilters = computed(
    () => !!(this.typeFilter() || this.statusFilter() || this.priorityFilter()),
  );
  private readonly projectId = computed(() => this.project().id);
  private readonly filters = computed(() => ({
    projectId: this.projectId(),
    status: this.statusFilter(),
    priority: this.priorityFilter(),
  }));

  private readonly loadedList = toSignal(
    toObservable(this.filters).pipe(
      switchMap(({ projectId, status, priority }) =>
        this.reload.pipe(
          startWith(undefined),
          switchMap(() =>
            this.loadItems(projectId, status, priority).pipe(
              map(({ items, total }): ListState => ({ kind: 'loaded', items, total })),
              catchError((error: HttpErrorResponse) =>
                of<ListState>({ kind: 'error', projectNotFound: error.status === 404 }),
              ),
              startWith(loading),
            ),
          ),
        ),
      ),
    ),
    { initialValue: loading },
  );

  protected readonly list = computed(() => {
    const state = this.loadedList();
    const type = this.typeFilter();
    if (state.kind !== 'loaded' || !type) {
      return state;
    }

    return { ...state, items: state.items.filter((item) => item.type === type) };
  });

  protected readonly selected = signal<WorkItemDto | null>(null);
  protected readonly saving = signal(false);
  protected readonly canWrite = computed(
    () => !this.project().isArchived && !this.changingProject() && !this.saving(),
  );
  protected readonly feedback = signal<{ text: string; error: boolean } | null>(null);
  protected readonly dialogError = signal('');
  protected readonly form = inject(FormBuilder).nonNullable.group({
    title: [
      '',
      [
        (control) => (control.value.trim() ? null : { required: true }),
        Validators.maxLength(this.maxTitleLength),
      ],
    ],
    type: ['Task' as WorkItemType],
    description: [''],
    completionCriteria: [''],
    status: ['Open' as WorkItemStatus],
    priority: ['Medium' as WorkItemPriority],
  });

  protected resetFilters(): void {
    this.typeFilter.set('');
    this.statusFilter.set('');
    this.priorityFilter.set('');
  }

  protected retry(): void {
    this.reload.next();
  }

  private loadItems(projectId: number, status: WorkItemStatus | '', priority: WorkItemPriority | '') {
    const items = this.api.list(projectId, status, priority);
    if (!status && !priority) {
      return items.pipe(map((items) => ({ items, total: items.length })));
    }

    return forkJoin({
      items,
      total: this.api.list(projectId, '', '').pipe(map((items) => items.length)),
    });
  }

  protected openEditor(trigger: HTMLButtonElement, item?: WorkItemDto): void {
    if (!this.canWrite()) {
      return;
    }

    this.prepareDialog(trigger, item ?? null);
    this.form.reset(
      item
        ? {
            title: item.title,
            type: item.type,
            description: item.description ?? '',
            completionCriteria: item.completionCriteria ?? '',
            status: item.status,
            priority: item.priority,
          }
        : undefined,
    );
    this.editDialog().nativeElement.showModal();
  }

  protected openDeletion(trigger: HTMLButtonElement, item: WorkItemDto): void {
    if (!this.canWrite()) {
      return;
    }

    this.prepareDialog(trigger, item);
    this.deleteDialog().nativeElement.showModal();
  }

  protected cancelDialog(event: Event): void {
    if (this.saving()) {
      event.preventDefault();
    }
  }

  protected dialogClosed(): void {
    this.trigger?.focus();
    this.trigger = null;
    this.projectIdAtOpen = null;
  }

  protected save(): void {
    if (!this.canWrite() || this.projectIdAtOpen !== this.project().id) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.editDialog().nativeElement.querySelector<HTMLInputElement>('#work-item-title')?.focus();
      return;
    }

    this.saving.set(true);
    this.dialogError.set('');
    const { status, ...details } = this.form.getRawValue();
    const item = this.selected();
    const projectId = this.projectIdAtOpen;
    const request = item
      ? this.api.update(projectId, item.id, { ...details, status })
      : this.api.create(projectId, details);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () =>
        this.complete(
          this.editDialog().nativeElement,
          item ? 'Work item updated.' : 'Work item created.',
        ),
      error: (error: HttpErrorResponse) =>
        this.handleError(error, this.editDialog().nativeElement, 'save'),
    });
  }

  protected delete(): void {
    const item = this.selected();
    if (!item || !this.canWrite() || this.projectIdAtOpen !== this.project().id) {
      return;
    }

    this.saving.set(true);
    this.dialogError.set('');
    this.api
      .delete(this.projectIdAtOpen, item.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.complete(this.deleteDialog().nativeElement, 'Work item deleted.'),
        error: (error: HttpErrorResponse) =>
          this.handleError(error, this.deleteDialog().nativeElement, 'delete'),
      });
  }

  private prepareDialog(trigger: HTMLButtonElement, item: WorkItemDto | null): void {
    this.trigger = trigger;
    this.projectIdAtOpen = this.project().id;
    this.selected.set(item);
    this.dialogError.set('');
    this.feedback.set(null);
  }

  private complete(dialog: HTMLDialogElement, message: string): void {
    this.saving.set(false);
    this.closeToList(dialog);
    this.feedback.set({ text: message, error: false });
    this.reload.next();
  }

  private closeToList(dialog: HTMLDialogElement): void {
    this.trigger = null;
    dialog.close();
    this.heading().nativeElement.focus();
  }

  private handleError(
    error: HttpErrorResponse,
    dialog: HTMLDialogElement,
    operation: 'save' | 'delete',
  ): void {
    this.saving.set(false);
    if (error.status === 409) {
      this.closeToList(dialog);
      this.projectConflict.emit();
      return;
    }

    if (error.status === 404) {
      this.closeToList(dialog);
      this.feedback.set({ text: 'The project or work item could not be found.', error: true });
      this.reload.next();
      return;
    }

    this.dialogError.set(
      error.status === 400
        ? 'Check the work item details and try again.'
        : `Could not confirm the ${operation}. Check the list before trying again.`,
    );
  }
}
