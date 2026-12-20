import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { By } from '@angular/platform-browser';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { App } from '../app';
import { routes } from '../app.routes';
import { API_ORIGIN, ownerAccessInterceptor } from '../auth/owner-access';
import { OwnerSession } from '../auth/owner-session';
import { ProjectsApi } from '../projects/projects-api';
import { WorkItemsApi } from '../projects/work-items/work-items-api';
import { DemoData } from './demo-data';
import { DemoWorkspace } from './demo-workspace';

describe('Demo workspace', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter(routes),
        provideHttpClient(withInterceptors([ownerAccessInterceptor])),
        provideHttpClientTesting(),
      ],
    });
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('opens a demo bookmark anonymously without resolving the private API origin', async () => {
    const resolveOrigin = vi.fn(() => null);
    TestBed.overrideProvider(API_ORIGIN, { useFactory: resolveOrigin });

    const fixture = TestBed.createComponent(App);
    const router = TestBed.inject(Router);
    fixture.detectChanges();
    await router.navigateByUrl('/demo/projects/1');
    await fixture.whenStable();

    const page: HTMLElement = fixture.nativeElement;
    expect(page.querySelector('h1')?.textContent).toContain('Community Garden Planner');
    expect(page.querySelector('.demo-notice')?.textContent).toContain('Reload the page');
    expect(page.querySelector('.back-link')?.getAttribute('href')).toBe('/demo');
    expect(page.textContent).toContain('Plan the spring planting schedule');
    expect(resolveOrigin).not.toHaveBeenCalled();

    await router.navigateByUrl('/projects/1');
    expect(router.url).toBe('/login?returnUrl=%2Fprojects%2F1');
    await fixture.whenStable();
    expect(page.querySelector('form')).toBeNull();
    expect(page.querySelector('[role="status"]')?.textContent).toContain('Owner sign-in is unavailable');
    expect(page.querySelector('a[href="/demo"]')?.textContent).toContain('Try the demo');
  });

  it('keeps demo changes across demo navigation and away from an active owner session', async () => {
    const origin = 'https://owner.example';
    TestBed.overrideProvider(API_ORIGIN, { useValue: origin });
    const http = TestBed.inject(HttpTestingController);
    const session = TestBed.inject(OwnerSession);
    const login = firstValueFrom(session.login('owner', 'a-test-password'));
    http.expectOne(`${origin}/api/auth/login`).flush({ accessToken: 'test-owner-token' });
    await login;

    const fixture = TestBed.createComponent(App);
    const router = TestBed.inject(Router);
    fixture.detectChanges();
    await router.navigateByUrl('/demo');
    await fixture.whenStable();
    const page: HTMLElement = fixture.nativeElement;
    const headerButtons = () => Array.from(page.querySelectorAll('header button'));
    const signOutButton = () => headerButtons().find(button => button.textContent?.trim() === 'Sign out');
    expect(signOutButton()).toBeUndefined();
    expect(page.querySelector('header button[aria-label="Dark mode"]')).not.toBeNull();
    expect(page.querySelector('a[href="/demo/projects/1"]')).not.toBeNull();

    const projects = fixture.debugElement.query(By.directive(DemoWorkspace)).injector.get(ProjectsApi);
    const project = await firstValueFrom(projects.create({
      name: 'Fictional test project', description: 'Demo only', category: 'Other',
    }));

    await router.navigateByUrl(`/demo/projects/${project.id}`);
    await fixture.whenStable();
    expect(page.querySelector('h1')?.textContent).toContain(project.name);
    await router.navigateByUrl('/demo');
    await fixture.whenStable();
    expect(page.querySelector(`a[href="/demo/projects/${project.id}"]`)).not.toBeNull();
    http.expectNone(() => true);
    expect(session.token()).toBe('test-owner-token');

    await router.navigateByUrl('/');
    http.expectOne(`${origin}/api/projects?status=All`).flush([]);
    await fixture.whenStable();
    expect(signOutButton()).toBeDefined();
    expect(page.textContent).not.toContain(project.name);
  });

  it('filters the demo project work items by type and resets without HTTP requests', async () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    await TestBed.inject(Router).navigateByUrl('/demo/projects/1');
    await fixture.whenStable();

    const page: HTMLElement = fixture.nativeElement;
    const typeFilter = page.querySelector<HTMLSelectElement>('#work-item-type-filter')!;
    const titles = () =>
      Array.from(page.querySelectorAll('.work-item h3'), (heading) => heading.textContent);
    const task = 'Plan the spring planting schedule';
    const bug = 'Watering reminders repeat after rescheduling';
    const count = () => page.querySelector('.work-item-count')?.textContent?.trim();

    expect(titles()).toEqual(expect.arrayContaining([task, bug]));
    expect(count()).toBe('2 of 2 work items');
    typeFilter.value = 'Bug';
    typeFilter.dispatchEvent(new Event('change', { bubbles: true }));
    fixture.detectChanges();

    expect(titles()).toEqual([bug]);
    expect(count()).toBe('1 of 2 work items');

    page.querySelector<HTMLButtonElement>('button[aria-label="Reset filters"]')!.click();
    fixture.detectChanges();
    expect(typeFilter.value).toBe('');
    expect(titles()).toEqual(expect.arrayContaining([task, bug]));
    expect(count()).toBe('2 of 2 work items');
    TestBed.inject(HttpTestingController).expectNone(() => true);
  });

  it('applies work item filters, project scoping, archive rules and cascade deletion', async () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    await TestBed.inject(Router).navigateByUrl('/demo');
    await fixture.whenStable();
    const demo = fixture.debugElement.query(By.directive(DemoWorkspace));
    const projects = demo.injector.get(ProjectsApi);
    const workItems = demo.injector.get(WorkItemsApi);

    const draft = { type: 'Task', title: ' Test irrigation ', priority: 'High',
      description: '   ', completionCriteria: null } as const;
    const task = await firstValueFrom(workItems.create(1, draft));
    expect(task).toMatchObject({ title: 'Test irrigation', description: null, status: 'Open' });
    await firstValueFrom(workItems.update(1, task.id, { ...draft, type: 'Bug', status: 'Done' }));
    expect(await firstValueFrom(workItems.list(1, 'Done', 'High')))
      .toEqual([expect.objectContaining({ id: task.id, type: 'Bug' })]);
    expect(await firstValueFrom(workItems.list(1, 'Done', 'Low'))).toEqual([]);
    await expect(firstValueFrom(workItems.delete(2, task.id))).rejects.toMatchObject({ status: 404 });

    await expect(firstValueFrom(projects.delete(1))).rejects.toMatchObject({ status: 409 });
    await firstValueFrom(projects.archive(1));
    expect((await firstValueFrom(projects.list('Archived'))).map(({ id }) => id)).toContain(1);
    expect(await firstValueFrom(workItems.list(1, 'Done', 'High'))).toHaveLength(1);
    await expect(firstValueFrom(workItems.create(1, draft))).rejects.toMatchObject({ status: 409 });
    await expect(firstValueFrom(workItems.delete(1, task.id))).rejects.toMatchObject({ status: 409 });

    await firstValueFrom(projects.restore(1));
    await firstValueFrom(projects.update(1, {
      name: 'Updated garden', description: 'Updated description', category: 'Web',
    }));
    expect(await firstValueFrom(projects.getById(1))).toMatchObject({ name: 'Updated garden' });
    await firstValueFrom(workItems.delete(1, task.id));
    expect(await firstValueFrom(workItems.list(1, 'Done', 'High'))).toEqual([]);

    await firstValueFrom(projects.archive(1));
    await firstValueFrom(projects.delete(1));
    expect(Array.from(demo.injector.get(DemoData).workItems.values()).map(({ projectId }) => projectId))
      .not.toContain(1);
    await expect(firstValueFrom(projects.getById(1))).rejects.toMatchObject({ status: 404 });
    await expect(firstValueFrom(workItems.list(1, '', ''))).rejects.toMatchObject({ status: 404 });
    expect(await firstValueFrom(workItems.list(2, '', ''))).toHaveLength(1);
  });
});
