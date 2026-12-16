import { DOCUMENT } from '@angular/common';
import { Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { FaIconComponent } from '@fortawesome/angular-fontawesome';
import { faMoon, faSun } from '@fortawesome/free-solid-svg-icons';

type Theme = 'light' | 'dark';

@Component({
  imports: [FaIconComponent],
  selector: 'app-theme-toggle',
  template: `
    <button
      type="button"
      class="theme-toggle"
      aria-label="Dark mode"
      title="Toggle color theme"
      [attr.aria-pressed]="isDark()"
      (click)="toggle()"
    >
      <fa-icon [icon]="isDark() ? sun : moon" aria-hidden="true" />
    </button>
  `,
  styles: `
    .theme-toggle {
      --theme-toggle-transition: 150ms cubic-bezier(0.16, 1, 0.3, 1);
      position: relative;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 36px;
      height: 36px;
      padding: 0;
      border: 1px solid light-dark(rgb(15 23 42 / 8%), rgb(255 255 255 / 8%));
      border-radius: 9999px;
      background: light-dark(var(--color-secondary), rgb(255 255 255 / 6%));
      color: var(--color-text-secondary);
      font-size: 15px;
      line-height: 1;
      cursor: pointer;
      transition: color var(--theme-toggle-transition),
        background-color var(--theme-toggle-transition),
        border-color var(--theme-toggle-transition);
    }

    .theme-toggle::after {
      content: '';
      position: absolute;
      /* Extend the hit area 4px beyond the outside edge of the border. */
      inset: -5px;
      border-radius: inherit;
    }

    .theme-toggle:hover {
      color: var(--color-text);
      background: light-dark(var(--color-secondary-hover), rgb(255 255 255 / 10%));
      border-color: light-dark(var(--color-border), rgb(255 255 255 / 14%));
    }

    .theme-toggle:focus-visible {
      outline: 2px solid transparent;
      box-shadow: 0 0 0 3px light-dark(rgb(79 70 229 / 35%), rgb(129 140 248 / 45%));
    }

    fa-icon {
      display: flex;
      pointer-events: none;
    }

    @media (prefers-reduced-motion: reduce) {
      .theme-toggle {
        transition-duration: 0s;
      }
    }
  `,
})
export class ThemeToggle {
  private readonly document = inject(DOCUMENT);
  private readonly root = this.document.documentElement;
  private readonly systemTheme = this.document.defaultView?.matchMedia?.('(prefers-color-scheme: dark)');
  private readonly systemDark = signal(this.systemTheme?.matches ?? false);
  private readonly preference = signal<Theme | null>(null);

  protected readonly moon = faMoon;
  protected readonly sun = faSun;
  protected readonly isDark = computed(() => {
    const preference = this.preference();
    return preference === null ? this.systemDark() : preference === 'dark';
  });

  constructor() {
    const theme = this.root.dataset['colorScheme'];
    if (theme === 'light' || theme === 'dark') {
      this.preference.set(theme);
    }

    const updateSystemTheme = (event: MediaQueryListEvent) => this.systemDark.set(event.matches);
    this.systemTheme?.addEventListener('change', updateSystemTheme);
    inject(DestroyRef).onDestroy(() => {
      this.systemTheme?.removeEventListener('change', updateSystemTheme);
    });
  }

  protected toggle(): void {
    const theme = this.isDark() ? 'light' : 'dark';
    this.root.dataset['colorScheme'] = theme;
    this.preference.set(theme);

    try {
      this.document.defaultView?.localStorage.setItem('theme', theme);
    } catch {
      // The selected theme remains active until the page is reloaded.
    }
  }
}
