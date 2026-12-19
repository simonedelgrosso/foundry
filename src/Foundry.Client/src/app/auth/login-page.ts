import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { API_ORIGIN } from './owner-access';
import { OwnerSession } from './owner-session';

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <section class="login">
      <h1 class="page-title">{{ signInAvailable ? 'Sign in' : 'Foundry' }}</h1>
      @if (signInAvailable) {
        @if (expired) {
          <p role="status">Your session ended. Sign in again to continue.</p>
        }
        <form (submit)="signIn($event)">
          <p class="required-fields-note"><span class="required-marker">*</span> Required fields</p>
          <div class="form-field">
            <label for="owner-username">
              Username <span class="required-marker" aria-hidden="true">*</span>
            </label>
            <input id="owner-username" type="text" autocomplete="username" autocapitalize="none"
              spellcheck="false" [formControl]="username" required maxlength="256" />
          </div>
          <div class="form-field">
            <label for="owner-password">
              Password <span class="required-marker" aria-hidden="true">*</span>
            </label>
            <input id="owner-password" type="password" autocomplete="current-password"
              [formControl]="password" required maxlength="128" />
          </div>
          @if (error()) {
            <p role="alert">{{ error() }}</p>
          }
          <button class="button button-primary" type="submit"
            [disabled]="pending() || username.invalid || password.invalid">Sign in</button>
        </form>
      } @else {
        <p role="status">Owner sign-in is unavailable on this site.</p>
      }
      <p class="demo-link"><a class="text-link" routerLink="/demo">Try the demo</a></p>
    </section>
  `,
  styles: `
    .login {
      max-width: 24rem;
      margin-inline: auto;
      padding: clamp(1.25rem, 5vw, 2rem);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-lg);
      background: var(--color-surface);
      box-shadow: var(--shadow-sm);
    }

    form {
      display: grid;
      gap: 1rem;
      margin-block-start: 1.5rem;
    }

    .demo-link { 
      margin: 1rem 0 0;
      text-align: center;
    }

    .form-field {
      display: grid;
      gap: .375rem;
      min-width: 0;
    }

    label { font-weight: 600; }

    input {
      width: 100%;
      min-width: 0;
      min-height: 2.75rem;
      padding: .5rem .625rem;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-base);
      background: var(--color-surface);
      color: var(--color-text);
    }

    [role='status'] {
      margin: .75rem 0 0;
      color: var(--color-text-secondary);
    }

    [role='alert'] {
      margin: 0;
      color: var(--color-error);
    }
  `,
})
export class LoginPage {
  private readonly session = inject(OwnerSession);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly signInAvailable = inject(API_ORIGIN) !== null;
  protected readonly username = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(256)],
  });
  protected readonly password = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(128)],
  });
  protected readonly pending = signal(false);
  protected readonly error = signal('');
  protected readonly expired = this.route.snapshot.queryParamMap.has('expired');

  protected signIn(event: Event): void {
    event.preventDefault();
    if (!this.signInAvailable || this.pending() || this.username.invalid || this.password.invalid) {
      return;
    }

    this.pending.set(true);
    this.error.set('');
    this.session.login(this.username.getRawValue().trim(), this.password.getRawValue())
      .pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.pending.set(false)))
      .subscribe({
        next: () => {
          this.password.reset();
          const target = this.route.snapshot.queryParamMap.get('returnUrl');
          const destination = target && /^\/projects\/\d+$/.test(target) ? target : '/';
          void this.router.navigateByUrl(destination, { replaceUrl: true });
        },
        error: (error: unknown) => {
          this.password.reset();
          if (error instanceof HttpErrorResponse && error.status === 429) {
            this.error.set('Too many sign-in requests. Try again in a minute.');
          } else {
            this.error.set(error instanceof HttpErrorResponse && error.status === 401
              ? 'Unable to sign in. Check your credentials or try again later.'
              : 'Sign-in failed. Try again.');
          }
        },
      });
  }
}
