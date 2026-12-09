import { Routes } from '@angular/router';
import { LoginPage } from './auth/login-page';
import { requireOwner } from './auth/owner-access';
import { DemoData } from './demo/demo-data';
import { DemoProjectsApi } from './demo/demo-projects-api';
import { DemoWorkItemsApi } from './demo/demo-work-items-api';
import { DemoWorkspace } from './demo/demo-workspace';
import { ProjectDetailsPage } from './projects/project-details-page';
import { ProjectsApi } from './projects/projects-api';
import { PROJECTS_HOME } from './projects/projects-home';
import { WorkItemsApi } from './projects/work-items/work-items-api';
import { ProjectsPage } from './projects/projects-page';

export const routes: Routes = [
  {
    path: 'demo',
    component: DemoWorkspace,
    providers: [
      DemoData,
      { provide: ProjectsApi, useClass: DemoProjectsApi },
      { provide: WorkItemsApi, useClass: DemoWorkItemsApi },
      { provide: PROJECTS_HOME, useValue: '/demo' },
    ],
    children: [
      { path: '', pathMatch: 'full', component: ProjectsPage, title: 'Demo projects | Foundry' },
      { path: 'projects/:id', component: ProjectDetailsPage, title: 'Demo project details | Foundry' },
    ],
  },
  { path: 'login', component: LoginPage, title: 'Sign in | Foundry' },
  { path: '', pathMatch: 'full', component: ProjectsPage, canActivate: [requireOwner], title: 'Projects | Foundry' },
  { path: 'projects/:id', component: ProjectDetailsPage, canActivate: [requireOwner], title: 'Project details | Foundry' },
];
