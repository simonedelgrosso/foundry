import { HttpErrorResponse } from '@angular/common/http';
import {
  Component,
  DestroyRef,
  ElementRef,
  inject,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { ProjectCategory, ProjectDto, projectCategories } from './project-contracts';
import { ProjectsApi } from './projects-api';

const requiredText: ValidatorFn = ({ value }) =>
  typeof value === 'string' && value.trim() ? null : { required: true };
const validCategory: ValidatorFn = ({ value }) =>
  projectCategories.includes(value) ? null : { category: true };
const formFields = ['name', 'description', 'category'] as const;
type FormField = (typeof formFields)[number];
type ServerErrors = Partial<Record<FormField | 'form', string[]>>;

function readServerErrors(error: HttpErrorResponse): ServerErrors {
  const validationErrors: unknown = error.error?.errors;
  if (error.status !== 400 || !validationErrors || typeof validationErrors !== 'object') {
    return {
      form: [
        error.status === 400
          ? 'Check the project details and try again.'
          : 'Could not confirm that the project was saved. Check the project list before trying again.',
      ],
    };
  }

  const result: ServerErrors = {};
  for (const [key, value] of Object.entries(validationErrors)) {
    if (Array.isArray(value)) {
      const field = formFields.find((field) => field === key.toLowerCase().replace(/^\$\./, ''));
      const target = field ?? 'form';
      const messages = value.filter((message): message is string => typeof message === 'string');
      result[target] = [...(result[target] ?? []), ...messages];
    }
  }

  return Object.values(result).some((messages) => messages.length > 0)
    ? result
    : { form: ['Check the project details and try again.'] };
}

@Component({
  selector: 'app-create-project-dialog',
  imports: [ReactiveFormsModule],
  templateUrl: './create-project-dialog.html',
  styleUrl: './create-project-dialog.scss',
})
export class CreateProjectDialog {
  private readonly api = inject(ProjectsApi);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');
  private trigger: HTMLButtonElement | null = null;

  readonly created = output<ProjectDto>();

  protected readonly categories = projectCategories;
  protected readonly maxNameLength = 255;
  protected readonly saving = signal(false);
  protected readonly serverErrors = signal<ServerErrors>({});
  protected readonly form = inject(FormBuilder).nonNullable.group({
    name: ['', [requiredText, Validators.maxLength(this.maxNameLength)]],
    description: ['', requiredText],
    category: ['Other' as ProjectCategory, validCategory],
  });

  open(trigger: HTMLButtonElement): void {
    this.trigger = trigger;
    this.form.reset();
    this.serverErrors.set({});
    this.dialog().nativeElement.showModal();
  }

  protected clearFieldError(field: FormField): void {
    if (this.serverErrors()[field]) {
      this.serverErrors.update((errors) => ({ ...errors, [field]: undefined }));
    }
  }

  protected cancel(event: Event): void {
    if (this.saving()) {
      event.preventDefault();
    }
  }

  protected close(): void {
    if (!this.saving()) {
      this.dialog().nativeElement.close();
    }
  }

  protected restoreFocus(): void {
    this.trigger?.focus();
    this.trigger = null;
  }

  protected submit(): void {
    if (this.saving()) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.dialog()
        .nativeElement.querySelector<HTMLElement>(
          'input.ng-invalid, textarea.ng-invalid, select.ng-invalid',
        )
        ?.focus();
      return;
    }

    this.serverErrors.set({});
    this.saving.set(true);
    this.api
      .create(this.form.getRawValue())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (project) => {
          this.saving.set(false);
          this.form.reset();
          this.close();
          this.created.emit(project);
        },
        error: (error: HttpErrorResponse) => {
          this.serverErrors.set(readServerErrors(error));
          this.saving.set(false);
        },
      });
  }
}
