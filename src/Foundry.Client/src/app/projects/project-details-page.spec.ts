import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, input, output } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from '../app.routes';
import { OwnerSession } from '../auth/owner-session';
import { ProjectDto } from './project-contracts';
import { ProjectDetailsPage } from './project-details-page';
import { ProjectsPage } from './projects-page';
import { ProjectWorkItems } from './work-items/project-work-items';

@Component({ selector: 'app-project-work-items', template: '' })
class ProjectWorkItemsStub {
  readonly project = input.required<ProjectDto>();
  readonly changingProject = input(false);
  readonly projectConflict = output<void>();
}

const project: ProjectDto = {
  id: 38,
  name: 'Build monitor',
  description: 'A dashboard for builds.\nIt also tracks failed jobs.',
  category: 'Web',
  isArchived: true,
};
const changes = {
  name: 'Release monitor',
  description: 'Tracks releases and deployment failures.',
  category: 'Desktop',
} as const;

describe('Project details', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes), provideHttpClient(), provideHttpClientTesting(),
        { provide: OwnerSession, useValue: { signedIn: () => true } },
      ],
    });
    TestBed.overrideComponent(ProjectDetailsPage, {
      remove: { imports: [ProjectWorkItems] },
      add: { imports: [ProjectWorkItemsStub] },
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  function expectDetails(id = project.id) {
    return http.expectOne({ method: 'GET', url: `/api/projects/${id}` });
  }

  async function openDeleteDialog() {
    const harness = await RouterTestingHarness.create('/projects/38');
    const page = harness.routeNativeElement!;
    expectDetails().flush(project);
    harness.detectChanges();

    const dialog = page.querySelector<HTMLDialogElement>('.delete-dialog')!;
    const trigger = page.querySelector<HTMLButtonElement>('.project-actions > .delete-button')!;
    const [cancel, confirm] = dialog.querySelectorAll('button');
    dialog.showModal = () => (dialog.open = true);
    dialog.close = () => (dialog.open = false);
    trigger.click();
    return { harness, page, dialog, trigger, cancel, confirm };
  }

  async function openEditDialog() {
    const harness = await RouterTestingHarness.create('/projects/38');
    const page = harness.routeNativeElement!;
    expectDetails().flush({ ...project, isArchived: false });
    harness.detectChanges();

    const dialog = page.querySelector<HTMLDialogElement>('dialog')!;
    const trigger = page.querySelector<HTMLButtonElement>('.details-header button')!;
    // jsdom does not implement the native modal lifecycle.
    dialog.showModal = () => {
      dialog.open = true;
    };
    dialog.close = () => {
      dialog.open = false;
      dialog.dispatchEvent(new Event('close'));
    };
    trigger.click();
    harness.detectChanges();

    return {
      harness,
      page,
      dialog,
      trigger,
      cancel: dialog.querySelector<HTMLButtonElement>('button[type="button"]')!,
      save: dialog.querySelector<HTMLButtonElement>('button[type="submit"]')!,
      name: dialog.querySelector<HTMLInputElement>('#project-name')!,
      description: dialog.querySelector<HTMLTextAreaElement>('#project-description')!,
      category: dialog.querySelector<HTMLSelectElement>('#project-category')!,
    };
  }

  function changeField(
    field: HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement,
    value: string,
    event = 'input',
  ): void {
    field.value = value;
    field.dispatchEvent(new Event(event, { bubbles: true }));
  }

  function submit(dialog: HTMLDialogElement): void {
    dialog.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
  }

  it('opens a project from the card description in a filtered list and returns to All', async () => {
    const harness = await RouterTestingHarness.create('/');
    const router = TestBed.inject(Router);
    http.expectOne('/api/projects?status=All').flush([]);
    const list = harness.routeNativeElement!;
    const archivedFilter = list.querySelector<HTMLButtonElement>('button.filter-badge:last-child')!;
    archivedFilter.click();
    http.expectOne('/api/projects?status=Archived').flush([project]);
    harness.detectChanges();

    expect(list.querySelectorAll('li a')).toHaveLength(1);
    const projectLink = list.querySelector<HTMLAnchorElement>('li > a')!;
    expect(projectLink.getAttribute('href')).toBe('/projects/38');
    const title = projectLink.querySelector('h2')!;
    expect(title.textContent).toBe(project.name);
    expect(projectLink.getAttribute('aria-labelledby')).toBe(title.id);
    projectLink.querySelector('p')!.click();
    await harness.fixture.whenStable();
    expect(router.url).toBe('/projects/38');
    expectDetails().flush(project);
    harness.detectChanges();

    const backLink = harness.routeNativeElement!.querySelector<HTMLAnchorElement>('.back-link')!;
    expect(backLink.getAttribute('href')).toBe('/');
    expect(
      backLink.querySelector('fa-icon[aria-hidden="true"] svg[data-icon="arrow-left"]'),
    ).not.toBeNull();
    expect(backLink.textContent?.trim()).toBe('Projects');
    backLink.click();
    await harness.fixture.whenStable();
    expect(router.url).toBe('/');
    http.expectOne({ method: 'GET', url: '/api/projects?status=All' }).flush([project]);
    harness.detectChanges();
    expect(harness.routeDebugElement?.componentInstance).toBeInstanceOf(ProjectsPage);
    expect(
      harness.routeNativeElement!.querySelector('[aria-pressed="true"]')?.textContent?.trim(),
    ).toBe('All');
  });

  it.each([true, false])(
    'loads a direct URL for a project with isArchived=%s',
    async (isArchived) => {
      const harness = await RouterTestingHarness.create('/projects/38');
      const page = harness.routeNativeElement!;
      expect(page.querySelector('h1')).toBeNull();
      expect(page.querySelector('[role="status"]')?.textContent).toContain('Loading project');
      expect(page.querySelector('.back-link')?.getAttribute('href')).toBe('/');

      expectDetails().flush({ ...project, isArchived });
      harness.detectChanges();

      expect(page.querySelector('h1')?.textContent).toBe(project.name);
      expect(page.querySelector('.description')?.textContent).toBe(project.description);
      expect([...page.querySelectorAll('dd')].map((field) => field.textContent?.trim())).toEqual([
        project.category,
        isArchived ? 'Archived' : 'Active',
      ]);
      expect(page.querySelector('.project-status')?.classList.contains('active')).toBe(!isArchived);
      expect(
        [...page.querySelectorAll('.project-actions > button')].map((button) =>
          button.textContent?.trim(),
        ),
      ).toEqual(
        isArchived ? ['Restore project', 'Delete permanently'] : ['Edit project', 'Archive project'],
      );
      expect(page.querySelector('[role="status"]')?.textContent).not.toContain('Loading project');
    },
  );

  it.each(['abc', '0', '-1', '1.5', '1e2', '2147483648'])(
    'shows an invalid ID state without requesting %s',
    async (id) => {
      const harness = await RouterTestingHarness.create(`/projects/${id}`);

      expect(harness.routeNativeElement?.querySelector('[role="alert"]')?.textContent).toContain(
        'Invalid project ID.',
      );
      expect(harness.routeNativeElement?.querySelector('.back-link')?.getAttribute('href')).toBe('/');
      http.expectNone({ method: 'GET' });
    },
  );

  it('shows the not-found state for a 404', async () => {
    const harness = await RouterTestingHarness.create('/projects/38');
    expectDetails().flush(null, { status: 404, statusText: 'Not Found' });
    harness.detectChanges();

    const page = harness.routeNativeElement!;
    expect(page.querySelector('[role="alert"]')?.textContent).toContain('Project not found.');
    expect(page.querySelector('button')).toBeNull();
  });

  it('retries a loading error with the current ID', async () => {
    const harness = await RouterTestingHarness.create('/projects/38');
    expectDetails().flush(null, { status: 500, statusText: 'Internal Server Error' });
    harness.detectChanges();

    const page = harness.routeNativeElement!;
    expect(page.querySelector('[role="alert"]')?.textContent).toContain('Could not load the project.');
    const retry = page.querySelector<HTMLButtonElement>('button')!;
    expect(retry.textContent?.trim()).toBe('Retry');
    retry.click();
    harness.detectChanges();
    expect(page.querySelector('h1')).toBeNull();
    expect(page.querySelector('[role="status"]')?.textContent).toContain('Loading project');
    expectDetails().flush(project);
    harness.detectChanges();
    expect(page.querySelector('h1')?.textContent).toBe(project.name);
  });

  it('cancels an in-flight request when the route ID changes', async () => {
    const harness = await RouterTestingHarness.create();
    const firstPage = await harness.navigateByUrl('/projects/38', ProjectDetailsPage);
    const previous = expectDetails();

    const currentPage = await harness.navigateByUrl('/projects/2147483647', ProjectDetailsPage);

    expect(currentPage).toBe(firstPage);
    expect(previous.cancelled).toBe(true);
    expectDetails(2_147_483_647).flush({ ...project, name: 'Current project' });
    harness.detectChanges();
    expect(harness.routeNativeElement?.querySelector('h1')?.textContent).toBe('Current project');
  });

  it('archives only after confirmation and refreshes the same detail', async () => {
    const harness = await RouterTestingHarness.create('/projects/38');
    const page = harness.routeNativeElement!;
    expectDetails().flush({ ...project, isArchived: false });
    harness.detectChanges();

    const archive = page.querySelector<HTMLButtonElement>('.project-actions > button:last-of-type')!;
    const dialog = page.querySelector<HTMLDialogElement>('.archive-dialog')!;
    dialog.showModal = () => (dialog.open = true);
    dialog.close = () => (dialog.open = false);
    const [cancel, confirm] = dialog.querySelectorAll('button');
    archive.click();
    expect(dialog.open).toBe(true);
    cancel.click();
    expect(dialog.open).toBe(false);
    expect(document.activeElement).toBe(archive);
    http.expectNone({ method: 'POST' });

    archive.click();
    confirm.click();
    confirm.click();
    const request = http.expectOne({ method: 'POST', url: '/api/projects/38/archive' });
    expect(request.request.body).toBeNull();
    request.flush(null, { status: 204, statusText: 'No Content' });
    expectDetails().flush(project);
    harness.detectChanges();

    expect(page.querySelector('.project-status')?.textContent?.trim()).toBe('Archived');
    expect(page.querySelector('.project-actions > button')?.textContent?.trim()).toBe('Restore project');
    expect(page.querySelector('[role="status"]')?.textContent).toContain('Project archived.');
    expect(document.activeElement).toBe(page.querySelector('.back-link'));
    expect(TestBed.inject(Router).url).toBe('/projects/38');
  });

  it('restores directly and retries only the GET if the refresh fails', async () => {
    const harness = await RouterTestingHarness.create('/projects/38');
    const page = harness.routeNativeElement!;
    expectDetails().flush(project);
    harness.detectChanges();

    const restore = page.querySelector<HTMLButtonElement>('.project-actions > button')!;
    restore.click();
    restore.click();
    const request = http.expectOne({ method: 'POST', url: '/api/projects/38/restore' });
    expect(request.request.body).toBeNull();
    request.flush(null, { status: 204, statusText: 'No Content' });
    expectDetails().flush(null, { status: 500, statusText: 'Internal Server Error' });
    harness.detectChanges();

    expect(page.querySelector('[role="status"]')?.textContent).toContain('Project restored.');
    expect(page.querySelector('[role="alert"]')?.textContent).toContain('Could not load the project.');
    page.querySelector<HTMLButtonElement>('button')!.click();
    http.expectNone({ method: 'POST' });
    expectDetails().flush({ ...project, isArchived: false });
    harness.detectChanges();

    expect(page.querySelector('.project-status')?.textContent?.trim()).toBe('Active');
    expect(page.querySelector('.project-actions > button')?.textContent?.trim()).toBe('Edit project');
  });

  it('explains a conflict and refreshes the available actions', async () => {
    const harness = await RouterTestingHarness.create('/projects/38');
    const page = harness.routeNativeElement!;
    expectDetails().flush(project);
    harness.detectChanges();

    page.querySelector<HTMLButtonElement>('.project-actions > button')!.click();
    http
      .expectOne({ method: 'POST', url: '/api/projects/38/restore' })
      .flush(null, { status: 409, statusText: 'Conflict' });
    expectDetails().flush({ ...project, isArchived: false });
    harness.detectChanges();

    expect(page.querySelector(':scope > [role="alert"]')?.textContent).toContain(
      'The project status changed.',
    );
    expect(page.querySelector('.project-actions > button')?.textContent?.trim()).toBe('Edit project');
  });

  it('cancels a pending status request when the current route changes', async () => {
    const harness = await RouterTestingHarness.create('/projects/38');
    expectDetails().flush(project);
    harness.detectChanges();
    harness.routeNativeElement!.querySelector<HTMLButtonElement>('.project-actions > button')!.click();
    const request = http.expectOne({ method: 'POST', url: '/api/projects/38/restore' });

    await harness.navigateByUrl('/projects/39', ProjectDetailsPage);
    expect(request.cancelled).toBe(true);
    expectDetails(39).flush({ ...project, id: 39 });
    harness.detectChanges();

    const restore = harness.routeNativeElement!.querySelector('.project-actions > button');
    expect(restore?.getAttribute('aria-disabled')).toBe('false');
    expect(harness.routeNativeElement?.querySelector('[role="status"]')?.textContent?.trim()).toBe('');
  });

  it('cancels deletion and restores focus without sending a DELETE', async () => {
    const { dialog, trigger, cancel } = await openDeleteDialog();
    expect(dialog.open).toBe(true);
    expect(dialog.querySelector('#delete-description')?.textContent).toContain(project.name);
    expect(cancel.hasAttribute('autofocus')).toBe(true);
    cancel.click();

    expect(dialog.open).toBe(false);
    expect(document.activeElement).toBe(trigger);
    http.expectNone({ method: 'DELETE' });
  });

  it('deletes once, prevents restore while pending and announces success on the All list', async () => {
    const { harness, page, trigger, confirm } = await openDeleteDialog();
    const restore = page.querySelector<HTMLButtonElement>('.project-actions > button')!;
    confirm.click();
    confirm.click();
    restore.click();
    trigger.click();
    harness.detectChanges();

    expect(restore.getAttribute('aria-disabled')).toBe('true');
    expect(page.querySelector('.delete-dialog[open]')).toBeNull();
    http.expectNone({ method: 'POST' });
    const request = http.expectOne({ method: 'DELETE', url: '/api/projects/38' });
    expect(request.request.body).toBeNull();
    request.flush(null, { status: 204, statusText: 'No Content' });
    await harness.fixture.whenStable();
    http.expectOne('/api/projects?status=All').flush([]);
    harness.detectChanges();
    await harness.fixture.whenStable();

    const list = harness.routeNativeElement!;
    expect(TestBed.inject(Router).url).toBe('/');
    expect(list.querySelector('[role="status"]')?.textContent).toContain('Project permanently deleted.');
    expect(document.activeElement).toBe(list.querySelector('h1'));
  });

  it.each([
    [404, 'Not Found', 'Project not found.'],
    [409, 'Conflict', 'The project status changed.'],
  ])('refreshes available actions after a %i deletion response', async (status, statusText, message) => {
    const { harness, page, confirm } = await openDeleteDialog();
    confirm.click();
    http.expectOne({ method: 'DELETE', url: '/api/projects/38' }).flush(null, { status, statusText });
    const refresh = expectDetails();
    if (status === 404) {
      refresh.flush(null, { status, statusText });
    } else {
      refresh.flush({ ...project, isArchived: false });
    }
    harness.detectChanges();

    expect(page.querySelector(':scope > [role="alert"]')?.textContent).toContain(message);
    expect(page.querySelector('.delete-button')).toBeNull();
    expect(page.querySelector('.project-actions > button')?.textContent?.trim() ?? null).toBe(
      status === 409 ? 'Edit project' : null,
    );
    http.expectNone({ method: 'DELETE' });
  });

  it('prefills the three fields and discards the draft on cancel', async () => {
    const { harness, page, dialog, trigger, cancel, name, description, category } =
      await openEditDialog();
    expect(dialog.open).toBe(true);
    expect(dialog.querySelector('h2')?.textContent).toBe('Edit project');
    expect(dialog.querySelectorAll('label .required-marker')).toHaveLength(3);
    expect([name.value, description.value, category.value]).toEqual([
      project.name,
      project.description,
      project.category,
    ]);

    changeField(name, changes.name);
    cancel.click();
    harness.detectChanges();

    expect(dialog.open).toBe(false);
    expect(document.activeElement).toBe(trigger);
    expect(page.querySelector('h1')?.textContent).toBe(project.name);
    http.expectNone({ method: 'PUT' });
    trigger.click();
    harness.detectChanges();
    expect(name.value).toBe(project.name);
  });

  it('sends only the three fields and updates the detail after a single successful PUT', async () => {
    const { harness, page, dialog, cancel, save, name, description, category } =
      await openEditDialog();
    changeField(name, changes.name);
    changeField(description, changes.description);
    changeField(category, changes.category, 'change');
    submit(dialog);
    harness.detectChanges();

    expect(save.disabled).toBe(true);
    expect(cancel.disabled).toBe(true);
    const escape = new Event('cancel', { cancelable: true });
    dialog.dispatchEvent(escape);
    expect(escape.defaultPrevented).toBe(true);
    submit(dialog);

    const put = http.expectOne({ method: 'PUT', url: '/api/projects/38' });
    expect(put.request.body).toEqual(changes);
    expect(page.querySelector('h1')?.textContent).toBe(project.name);
    put.flush({ ...project, ...changes, isArchived: false });
    harness.detectChanges();

    expect(dialog.open).toBe(false);
    expect(page.querySelector('h1')?.textContent).toBe(changes.name);
    expect(page.querySelector('.description')?.textContent).toBe(changes.description);
    expect(page.querySelector('.project-meta dd')?.textContent).toBe(changes.category);
    expect(TestBed.inject(Router).url).toBe('/projects/38');
  });

  it('keeps the draft and the original detail after a validation error', async () => {
    const { harness, page, dialog, save, name, description } = await openEditDialog();
    changeField(name, changes.name);
    changeField(description, changes.description);
    submit(dialog);
    http
      .expectOne({ method: 'PUT', url: '/api/projects/38' })
      .flush(
        { errors: { Description: ['Check the description.'] } },
        { status: 400, statusText: 'Bad Request' },
      );
    harness.detectChanges();

    expect(dialog.open).toBe(true);
    expect(save.disabled).toBe(false);
    expect(name.value).toBe(changes.name);
    expect(description.value).toBe(changes.description);
    expect(dialog.querySelector('#project-description-error')?.textContent).toContain(
      'Check the description.',
    );
    expect(page.querySelector('h1')?.textContent).toBe(project.name);
    expect(page.querySelector('.description')?.textContent).toBe(project.description);
  });

  it.each([
    [404, 'Not Found', 'Project not found.'],
    [409, 'Conflict', 'This project is archived.'],
  ])(
    'shows a %i save rejection and refreshes the detail when closed',
    async (status, statusText, message) => {
      const { harness, page, dialog, cancel, save, name } = await openEditDialog();
      changeField(name, changes.name);
      submit(dialog);
      http
        .expectOne({ method: 'PUT', url: '/api/projects/38' })
        .flush(null, { status, statusText });
      harness.detectChanges();

      expect(dialog.open).toBe(true);
      expect(name.value).toBe(changes.name);
      expect(save.disabled).toBe(true);
      expect(dialog.querySelector('[role="alert"]')?.textContent).toContain(message);
      expect(page.querySelector('h1')?.textContent).toBe(project.name);
      submit(dialog);
      http.expectNone({ method: 'PUT' });
      http.expectNone({ method: 'GET' });

      cancel.click();
      const refresh = expectDetails();
      if (status === 404) {
        refresh.flush(null, { status, statusText });
      } else {
        refresh.flush(project);
      }
      harness.detectChanges();

      expect(page.querySelector('.details-header button')?.textContent?.trim() ?? null).toBe(
        status === 404 ? null : 'Restore project',
      );
      expect(page.textContent).toContain(status === 404 ? 'Project not found.' : 'Archived');
      expect(document.activeElement).toBe(page.querySelector('.back-link'));
    },
  );
});
