import { Injectable, inject } from '@angular/core';
import { ProjectDetails, ProjectDto, ProjectStatusFilter } from '../projects/project-contracts';
import { ProjectsApi } from '../projects/projects-api';
import { DemoData, demoError, demoOperation } from './demo-data';

@Injectable()
export class DemoProjectsApi implements Pick<ProjectsApi, keyof ProjectsApi> {
  private readonly data = inject(DemoData);

  list(status: ProjectStatusFilter) {
    return demoOperation(() => Array.from(this.data.projects.values())
      .filter((project) => status === 'All' || project.isArchived === (status === 'Archived'))
      .map((project) => ({ ...project })));
  }

  getById(id: number) {
    return demoOperation(() => ({ ...this.data.project(id) }));
  }

  create(request: ProjectDetails) {
    return demoOperation(() => {
      const project: ProjectDto = {
        ...request, id: this.data.nextProjectId++, isArchived: false,
      };
      this.data.projects.set(project.id, project);
      return { ...project };
    });
  }

  update(id: number, request: ProjectDetails) {
    return demoOperation(() => {
      const project = { ...this.data.activeProject(id), ...request };
      this.data.projects.set(id, project);
      return { ...project };
    });
  }

  archive(id: number) {
    return this.setArchived(id, true);
  }

  restore(id: number) {
    return this.setArchived(id, false);
  }

  delete(id: number) {
    return demoOperation(() => {
      if (!this.data.project(id).isArchived) {
        throw demoError(409, 'Cannot delete an active project.');
      }
      this.data.projects.delete(id);
      for (const [itemId, item] of this.data.workItems) {
        if (item.projectId === id) {
          this.data.workItems.delete(itemId);
        }
      }
    });
  }

  private setArchived(id: number, isArchived: boolean) {
    return demoOperation(() => {
      const project = this.data.project(id);
      if (project.isArchived === isArchived) {
        throw demoError(409, isArchived
          ? 'Cannot archive an archived project.'
          : 'Cannot restore an active project.');
      }
      this.data.projects.set(id, { ...project, isArchived });
    });
  }
}
