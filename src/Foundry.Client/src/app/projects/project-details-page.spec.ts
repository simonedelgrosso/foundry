import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from '../app.routes';
import { ProjectDto } from './project-contracts';
import { ProjectDetailsPage } from './project-details-page';
import { ProjectsPage } from './projects-page';

const project: ProjectDto = {
  id: 38,
  name: 'Build monitor',
  description: 'A dashboard for builds.\nIt also tracks failed jobs.',
  category: 'Web',
  isArchived: true,
};

describe('Project details', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter(routes), provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  function expectDetails(id = project.id) {
    return http.expectOne({ method: 'GET', url: `/api/projects/${id}` });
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

  it.each([true, false])('loads a direct URL for a project with isArchived=%s', async (isArchived) => {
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
    expect(page.querySelector('[role="status"]')?.textContent).not.toContain('Loading project');
  });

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
});
