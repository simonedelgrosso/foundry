import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { App } from './app';

describe('App', () => {
  it('renders the Foundry shell and its main route outlet', () => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([]), provideHttpClient()],
    });

    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const shell: HTMLElement = fixture.nativeElement;
    expect(shell.querySelector('header')?.textContent).toContain('Foundry');
    expect(shell.querySelector('.app-brand-prefix[aria-hidden="true"]')?.textContent).toBe('>');
    expect(shell.querySelector('main router-outlet')).not.toBeNull();
  });
});
