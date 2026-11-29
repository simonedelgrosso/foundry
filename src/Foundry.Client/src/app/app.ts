import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  template: `
    <header class="app-header">
      <div class="app-container app-brand">
        <span class="app-brand-prefix" aria-hidden="true">&gt;</span>Foundry
      </div>
    </header>
    <main class="app-container app-main" id="main">
      <router-outlet />
    </main>
  `,
})
export class App {}
