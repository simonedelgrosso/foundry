import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ProjectDto, ProjectStatusFilter } from './project-contracts';
import { ProjectsPage } from './projects-page';

const activeProject: ProjectDto = {
  id: 41,
  name: 'Build monitor',
  description: 'A dashboard for builds.',
  category: 'Web',
  isArchived: false,
};
const archivedProject: ProjectDto = {
  ...activeProject,
  id: 38,
  name: 'Old dashboard',
  isArchived: true,
};

describe('Projects page', () => {
  let fixture: ComponentFixture<ProjectsPage>;
  let page: HTMLElement;
  let http: HttpTestingController;
  let dialog: HTMLDialogElement;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    fixture = TestBed.createComponent(ProjectsPage);
    http = TestBed.inject(HttpTestingController);
    page = fixture.nativeElement;
    fixture.detectChanges();

    dialog = page.querySelector('dialog')!;
    // jsdom does not implement the native modal lifecycle.
    dialog.showModal = () => {
      dialog.open = true;
    };
    dialog.close = () => {
      dialog.open = false;
      dialog.dispatchEvent(new Event('close'));
    };
  });

  afterEach(() => http.verify());

  function expectList(status: ProjectStatusFilter) {
    return http.expectOne({ method: 'GET', url: `/api/projects?status=${status}` });
  }

  function selectFilter(status: ProjectStatusFilter) {
    const button = [...page.querySelectorAll<HTMLButtonElement>('.filter-badge')].find(
      (badge) => badge.textContent?.trim() === status,
    )!;
    button.click();
    fixture.detectChanges();
  }

  function openDialog() {
    page.querySelector<HTMLButtonElement>('.page-heading button')!.click();
    fixture.detectChanges();
  }

  function setText(id: string, value: string) {
    const field = dialog.querySelector<HTMLInputElement | HTMLTextAreaElement>(`#${id}`)!;
    field.value = value;
    field.dispatchEvent(new Event('input', { bubbles: true }));
  }

  function setCategory(value: ProjectDto['category']) {
    const category = dialog.querySelector<HTMLSelectElement>('#project-category')!;
    category.value = value;
    category.dispatchEvent(new Event('change', { bubbles: true }));
  }

  function fillForm() {
    setText('project-name', activeProject.name);
    setText('project-description', activeProject.description);
    setCategory(activeProject.category);
  }

  function submit() {
    dialog.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    fixture.detectChanges();
  }

  it('loads all projects initially and renders the API data in response order', () => {
    expect(page.textContent).toContain('Loading projects');
    expectList('All').flush([archivedProject, activeProject]);
    fixture.detectChanges();

    expect(
      [...page.querySelectorAll('.project-card h2')].map((title) => title.textContent),
    ).toEqual([archivedProject.name, activeProject.name]);
    expect(
      [...page.querySelectorAll('.project-card .project-status')].map((badge) =>
        badge.textContent?.trim(),
      ),
    ).toEqual(['Archived', 'Active']);
    expect(page.textContent).toContain(activeProject.description);
    expect(page.textContent).not.toContain('Loading projects');
    expect(page.querySelector('.filter-badge[aria-pressed="true"]')?.textContent?.trim()).toBe(
      'All',
    );
    selectFilter('All');
    http.expectNone({ method: 'GET' });
  });

  it('cancels stale requests after rapid filter changes and shows the selected empty state', () => {
    const initial = expectList('All');
    selectFilter('Active');
    const active = expectList('Active');
    selectFilter('Archived');

    expect(initial.cancelled).toBe(true);
    expect(active.cancelled).toBe(true);
    expectList('Archived').flush([]);
    fixture.detectChanges();
    expect(page.textContent).toContain('No archived projects.');
    const selected = page.querySelectorAll('.filter-badge[aria-pressed="true"]');
    expect([...selected].map((button) => button.textContent?.trim())).toEqual(['Archived']);
  });

  it('retries a failed GET with the selected filter', () => {
    expectList('All').flush([]);
    selectFilter('Active');
    expectList('Active').flush(null, { status: 500, statusText: 'Internal Server Error' });
    fixture.detectChanges();
    expect(page.querySelector('[role="alert"]')?.textContent).toContain('Could not load projects.');

    page.querySelector<HTMLButtonElement>('.list-error button')!.click();
    expectList('Active').flush([activeProject]);
    fixture.detectChanges();
    expect(page.textContent).toContain(activeProject.name);
  });

  it('marks all required project fields and explains the indicator', () => {
    expectList('All').flush([]);
    openDialog();

    expect(dialog.querySelector('.required-fields-note')?.textContent).toContain('Required fields');
    for (const id of ['project-name', 'project-description', 'project-category']) {
      expect(dialog.querySelector(`#${id}`)?.hasAttribute('required')).toBe(true);
      expect(dialog.querySelector(`label[for="${id}"] .required-marker[aria-hidden="true"]`)?.textContent)
        .toBe('*');
    }
  });

  it('defaults to Other and rejects whitespace and names longer than 255 characters', () => {
    expectList('All').flush([]);
    openDialog();
    expect(dialog.querySelector('select')?.value).toBe('Other');

    setText('project-name', 'a'.repeat(256));
    setText('project-description', '  ');
    submit();

    http.expectNone({ method: 'POST' });
    expect(dialog.textContent).toContain('Use 255 characters or fewer.');
    expect(dialog.textContent).toContain('Enter a project description.');
    expect(dialog.querySelector('#project-name')?.getAttribute('aria-invalid')).toBe('true');
  });

  it('submits once, moves from Archived to Active and displays the persisted project', () => {
    expectList('All').flush([]);
    selectFilter('Archived');
    expectList('Archived').flush([archivedProject]);
    openDialog();
    fillForm();
    submit();
    submit();

    const post = http.expectOne({ method: 'POST', url: '/api/projects' });
    expect(post.request.body).toEqual({
      name: activeProject.name,
      description: activeProject.description,
      category: activeProject.category,
    });
    expect(dialog.textContent).toContain('Saving project');
    expect(dialog.dispatchEvent(new Event('cancel', { cancelable: true }))).toBe(false);
    expect(dialog.open).toBe(true);
    post.flush(activeProject, { status: 201, statusText: 'Created' });
    expectList('Active').flush([activeProject]);
    fixture.detectChanges();

    expect(dialog.open).toBe(false);
    expect(page.querySelector('.filter-badge[aria-pressed="true"]')?.textContent?.trim()).toBe(
      'Active',
    );
    expect(page.textContent).toContain(`Project “${activeProject.name}” created.`);
    expect(page.querySelector('.project-card')?.textContent).toContain(activeProject.name);
    openDialog();
    expect(dialog.querySelector('input')?.value).toBe('');
    expect(dialog.querySelector('select')?.value).toBe('Other');
  });

  it('maps 400 field errors and keeps unknown errors and form values in the dialog', () => {
    expectList('All').flush([]);
    openDialog();
    fillForm();
    submit();
    http.expectOne({ method: 'POST' }).flush(
      {
        errors: {
          Name: ['Check the name.'],
          '$.category': ['Check the category.'],
          '': ['Check the project.'],
        },
      },
      { status: 400, statusText: 'Bad Request' },
    );
    fixture.detectChanges();

    expect(dialog.open).toBe(true);
    expect(dialog.querySelector('input')?.value).toBe(activeProject.name);
    expect(dialog.querySelector('#project-name-error')?.textContent).toContain('Check the name.');
    expect(dialog.querySelector('#project-category-error')?.textContent).toContain(
      'Check the category.',
    );
    expect(dialog.querySelector('[role="alert"]')?.textContent).toContain('Check the project.');

    setText('project-name', 'Updated name');
    fixture.detectChanges();
    expect(dialog.querySelector('#project-name-error')?.textContent).not.toContain(
      'Check the name.',
    );
  });

  it.each(['network', 'server'])('keeps entered values after a %s save failure', (failure) => {
    expectList('All').flush([]);
    openDialog();
    fillForm();
    submit();
    const post = http.expectOne({ method: 'POST' });
    if (failure === 'network') {
      post.error(new ProgressEvent('error'));
    } else {
      post.flush(
        { detail: 'Internal details' },
        { status: 500, statusText: 'Internal Server Error' },
      );
    }
    fixture.detectChanges();

    expect(dialog.open).toBe(true);
    expect(dialog.querySelector('textarea')?.value).toBe(activeProject.description);
    expect(dialog.querySelector('[role="alert"]')?.textContent).toContain('Could not confirm');
    expect(dialog.textContent).not.toContain('Internal details');
    expect(dialog.querySelector<HTMLButtonElement>('button[type="submit"]')?.disabled).toBe(false);
  });

  it('preserves creation confirmation when the refresh fails and retries only the GET', () => {
    expectList('All').flush([]);
    openDialog();
    fillForm();
    submit();
    http.expectOne({ method: 'POST' }).flush(activeProject, { status: 201, statusText: 'Created' });
    expectList('All').flush(null, { status: 500, statusText: 'Internal Server Error' });
    fixture.detectChanges();

    expect(page.textContent).toContain(`Project “${activeProject.name}” created.`);
    expect(page.textContent).toContain('Could not load projects.');
    page.querySelector<HTMLButtonElement>('.list-error button')!.click();
    expectList('All').flush([activeProject]);
  });
});
