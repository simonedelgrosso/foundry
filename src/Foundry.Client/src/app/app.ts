import { Component, computed, inject, signal } from '@angular/core';
import { PRIMARY_OUTLET, Router, RouterOutlet } from '@angular/router';
import { finalize } from 'rxjs';
import { OwnerSession } from './auth/owner-session';
import { ThemeToggle } from './theme-toggle';

@Component({
  imports: [RouterOutlet, ThemeToggle],
  selector: 'app-root',
  template: `
    <header class="app-header">
      <div class="app-container app-header-content">
        <div class="app-brand">
          <span class="app-brand-prefix" aria-hidden="true">&gt;</span>Foundry
        </div>
        <div class="app-header-actions">
          <app-theme-toggle />
          @if (session.signedIn() && !inDemo()) {
            <button type="button" class="button button-secondary"
              [disabled]="signingOut()" (click)="signOut()">Sign out</button>
          }
        </div>
      </div>
    </header>
    <main class="app-container app-main" id="main">
      @if (logoutFailed() && session.signedIn() && !inDemo()) {
        <p role="alert">Could not sign out. Try again.</p>
      }
      <router-outlet />
    </main>
  `,
  styles: `
    .app-header-content { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
    .app-header-actions { display: flex; align-items: center; gap: 0.5rem; }
  `,
})
export class App {
  protected readonly session = inject(OwnerSession);
  private readonly router = inject(Router);
  protected readonly inDemo = computed(() =>
    this.router.lastSuccessfulNavigation()?.finalUrl?.root.children[PRIMARY_OUTLET]?.segments[0]?.path === 'demo'
  );
  protected readonly signingOut = signal(false);
  protected readonly logoutFailed = signal(false);

  protected signOut(): void {
    if (this.signingOut()) {
      return;
    }

    this.signingOut.set(true);
    this.logoutFailed.set(false);
    this.session.logout().pipe(finalize(() => this.signingOut.set(false))).subscribe({
      next: () => void this.router.navigate(['/login'], { replaceUrl: true }),
      error: () => this.logoutFailed.set(true),
    });
  }
}
