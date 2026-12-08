import { Routes } from '@angular/router';
import { LoginPage } from './auth/login-page';
import { requireOwner } from './auth/owner-access';
import { ProjectsPage } from './projects/projects-page';
import { ProjectDetailsPage } from './projects/project-details-page';

export const routes: Routes = [
  { path: 'login', component: LoginPage, title: 'Sign in | Foundry' },
  { path: '', pathMatch: 'full', component: ProjectsPage, canActivate: [requireOwner], title: 'Projects | Foundry' },
  { path: 'projects/:id', component: ProjectDetailsPage, canActivate: [requireOwner], title: 'Project details | Foundry' },
];
