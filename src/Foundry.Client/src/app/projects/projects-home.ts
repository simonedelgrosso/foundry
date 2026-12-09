import { InjectionToken } from '@angular/core';

export const PROJECTS_HOME = new InjectionToken<string>('Projects list route', {
  providedIn: 'root',
  factory: () => '/',
});
