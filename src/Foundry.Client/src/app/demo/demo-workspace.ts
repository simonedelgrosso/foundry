import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  template: `
    <p class="demo-notice">
      <strong>Demo.</strong> You’re working with fictional data. Reload the page to reset your changes.
    </p>
    <router-outlet />
  `,
  styles: `
    .demo-notice {
      margin: 0 0 1.5rem;
      padding: .75rem 1rem;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-base);
      background: var(--color-surface);
    }
  `,
})
export class DemoWorkspace {}
