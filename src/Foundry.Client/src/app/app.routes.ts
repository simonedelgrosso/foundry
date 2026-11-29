import { Routes } from '@angular/router';
import { ProjectsPage } from './projects/projects-page';
import { ProjectDetailsPage } from './projects/project-details-page';

export const routes: Routes = [
  { path: '', pathMatch: 'full', component: ProjectsPage, title: 'Projects | Foundry' },
  { path: 'projects/:id', component: ProjectDetailsPage, title: 'Project details | Foundry' },
];
