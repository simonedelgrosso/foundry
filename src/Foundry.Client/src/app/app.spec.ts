import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { vi } from 'vitest';
import { App } from './app';

describe('App', () => {
  const root = document.documentElement;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([]), provideHttpClient()],
    });
  });

  afterEach(() => {
    delete root.dataset['colorScheme'];
    localStorage.removeItem('theme');
    vi.unstubAllGlobals();
    vi.restoreAllMocks();
  });

  it('renders the Foundry shell and its main route outlet', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const shell: HTMLElement = fixture.nativeElement;
    expect(shell.querySelector('header')?.textContent).toContain('Foundry');
    expect(shell.querySelector('.app-brand-prefix[aria-hidden="true"]')?.textContent).toBe('>');
    expect(shell.querySelector('main router-outlet')).not.toBeNull();
  });

  it('follows changes to the system preference until a theme is selected', () => {
    const mediaQuery = Object.assign(new EventTarget(), { matches: false });
    vi.stubGlobal('matchMedia', vi.fn().mockReturnValue(mediaQuery));
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const toggle: HTMLButtonElement = fixture.nativeElement.querySelector('[aria-label="Dark mode"]');
    expect(toggle.getAttribute('aria-pressed')).toBe('false');

    mediaQuery.dispatchEvent(Object.assign(new Event('change'), { matches: true }));
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-pressed')).toBe('true');

    toggle.click();
    fixture.detectChanges();
    expect(root.dataset['colorScheme']).toBe('light');
    expect(localStorage.getItem('theme')).toBe('light');

    mediaQuery.dispatchEvent(Object.assign(new Event('change'), { matches: true }));
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-pressed')).toBe('false');
  });

  it('reflects the theme applied before Angular starts and saves the opposite theme', () => {
    root.dataset['colorScheme'] = 'light';
    vi.stubGlobal('matchMedia', vi.fn().mockReturnValue(
      Object.assign(new EventTarget(), { matches: true }),
    ));
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const toggle: HTMLButtonElement = fixture.nativeElement.querySelector('[aria-label="Dark mode"]');
    expect(toggle.getAttribute('aria-pressed')).toBe('false');

    toggle.click();
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-pressed')).toBe('true');
    expect(root.dataset['colorScheme']).toBe('dark');
    expect(localStorage.getItem('theme')).toBe('dark');
  });

  it('changes the theme for the current page when storage is blocked', () => {
    vi.spyOn(Storage.prototype, 'setItem').mockImplementation(() => {
      throw new DOMException('Storage is blocked', 'SecurityError');
    });
    root.dataset['colorScheme'] = 'light';
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const toggle: HTMLButtonElement = fixture.nativeElement.querySelector('[aria-label="Dark mode"]');

    toggle.click();
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-pressed')).toBe('true');
    expect(root.dataset['colorScheme']).toBe('dark');
  });
});
