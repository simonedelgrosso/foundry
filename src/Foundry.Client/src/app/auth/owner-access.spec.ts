import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, DOCUMENT } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { firstValueFrom } from 'rxjs';
import { vi } from 'vitest';
import { LoginPage } from './login-page';
import { API_ORIGIN, ownerAccessInterceptor, requireOwner } from './owner-access';
import { OwnerSession } from './owner-session';

@Component({ template: '<h1>Project</h1>' })
class ProjectPage {}

describe('Owner access', () => {
  const api = 'https://foundry.example.test';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([ownerAccessInterceptor])),
        provideHttpClientTesting(),
        provideRouter([
          { path: 'login', component: LoginPage },
          { path: 'projects/:id', component: ProjectPage, canActivate: [requireOwner] },
        ]),
        { provide: API_ORIGIN, useValue: api },
      ],
    });
  });

  afterEach(() => TestBed.inject(HttpTestingController).verify());

  it('marks both required sign-in fields and explains the indicator', async () => {
    const harness = await RouterTestingHarness.create('/login');
    const page = harness.routeNativeElement!;

    expect(page.querySelector('.required-fields-note')?.textContent).toContain('Required fields');
    for (const id of ['owner-username', 'owner-password']) {
      expect(page.querySelector(`#${id}`)?.hasAttribute('required')).toBe(true);
      expect(page.querySelector(`label[for="${id}"] .required-marker[aria-hidden="true"]`)?.textContent)
        .toBe('*');
    }
  });

  it('signs in at the configured API and opens the requested project', async () => {
    const requests = TestBed.inject(HttpTestingController);
    const harness = await RouterTestingHarness.create('/projects/42');
    const router = TestBed.inject(Router);
    expect(router.url).toContain('/login');

    const page = harness.routeNativeElement!;
    const username = page.querySelector<HTMLInputElement>('input[autocomplete="username"]')!;
    username.value = 'Nightjar-27';
    username.dispatchEvent(new Event('input'));
    const password = page.querySelector<HTMLInputElement>('input[type="password"]')!;
    password.value = 'test only passphrase';
    password.dispatchEvent(new Event('input'));
    page.querySelector('form')!.dispatchEvent(new Event('submit'));

    const login = requests.expectOne(api + '/api/auth/login');
    expect(login.request.body).toEqual({ username: 'Nightjar-27', password: 'test only passphrase' });
    expect(login.request.headers.has('Authorization')).toBe(false);
    login.flush({ accessToken: 'test-token' });
    await harness.fixture.whenStable();

    expect(router.url).toBe('/projects/42');
    expect(harness.routeNativeElement?.textContent).toContain('Project');
  });

  it('only adds credentials to the configured API and clears a rejected session', () => {
    const requests = TestBed.inject(HttpTestingController);
    const session = TestBed.inject(OwnerSession);
    const router = TestBed.inject(Router);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    const http = TestBed.inject(HttpClient);
    session.login('Nightjar-27', 'test only passphrase').subscribe();
    requests.expectOne(api + '/api/auth/login').flush({ accessToken: 'test-token' });

    http.get('https://elsewhere.example.test/api/projects').subscribe();
    const external = requests.expectOne('https://elsewhere.example.test/api/projects');
    expect(external.request.headers.has('Authorization')).toBe(false);
    external.flush([]);

    http.get('/api/projects').subscribe({ error: () => undefined });
    const list = requests.expectOne(api + '/api/projects');
    expect(list.request.headers.get('Authorization')).toBe('Bearer test-token');
    list.flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(session.signedIn()).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/login'], expect.objectContaining({ replaceUrl: true }));
  });

  it('rejects sign-in before sending credentials when the API is unavailable', async () => {
    TestBed.overrideProvider(API_ORIGIN, { useValue: null });
    const requests = TestBed.inject(HttpTestingController);

    await expect(firstValueFrom(TestBed.inject(OwnerSession).login('owner', 'test only')))
      .rejects.toThrow('The Foundry API origin is required');
    requests.expectNone(() => true);
  });
});

describe('API origin outside local development', () => {
  it('reports the API as unavailable when the deployment has no API origin', () => {
    TestBed.configureTestingModule({
      providers: [{
        provide: DOCUMENT,
        useValue: { location: { hostname: 'owner.github.io' }, querySelector: () => null },
      }],
    });

    expect(TestBed.inject(API_ORIGIN)).toBeNull();
  });
});
