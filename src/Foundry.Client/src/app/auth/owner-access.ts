import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { DOCUMENT, inject, InjectionToken } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { tap } from 'rxjs';
import { OwnerSession } from './owner-session';

export const API_ORIGIN = new InjectionToken<string | null>('Foundry API origin', {
  providedIn: 'root',
  factory: () => {
    const document = inject(DOCUMENT);
    const origin = document
      .querySelector<HTMLMetaElement>('meta[name="foundry-api-origin"]')
      ?.content.trim();
    if (!origin) {
      if (['localhost', '127.0.0.1', '[::1]'].includes(document.location?.hostname ?? '')) {
        return '';
      }
      return null;
    }

    const url = new URL(origin);
    if (url.protocol !== 'https:' || url.origin !== origin) {
      throw new Error('The Foundry API origin must be an HTTPS origin without a path.');
    }
    return origin;
  },
});

export const requireOwner: CanActivateFn = (_route, state) =>
  inject(OwnerSession).signedIn()
    ? true
    : inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });

export const ownerAccessInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/api/')) {
    return next(request);
  }

  const session = inject(OwnerSession);
  const router = inject(Router);
  const origin = inject(API_ORIGIN);
  if (origin === null) {
    throw new Error('The Foundry API origin is required outside local development.');
  }

  const url = origin + request.url;
  const token = request.url === '/api/auth/login' ? null : session.token();
  const headers = token ? request.headers.set('Authorization', `Bearer ${token}`) : request.headers;

  return next(request.clone({ url, headers })).pipe(
    tap({
      error: (error: unknown) => {
        if (error instanceof HttpErrorResponse && error.status === 401 &&
            token !== null && session.token() === token) {
          session.clear();
          void router.navigate(['/login'], {
            queryParams: { returnUrl: router.url, expired: true },
            replaceUrl: true,
          });
        }
      },
    }),
  );
};
