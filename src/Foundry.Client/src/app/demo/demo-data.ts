import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { asapScheduler, map, scheduled } from 'rxjs';
import { ProjectDto } from '../projects/project-contracts';
import { WorkItemDto } from '../projects/work-items/work-item-contracts';

export function demoOperation<T>(operation: () => T) {
  return scheduled([undefined], asapScheduler).pipe(map(operation));
}

export function demoError(status: 404 | 409, title: string): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { status, title } });
}

@Injectable()
export class DemoData {
  readonly projects = new Map<number, ProjectDto>([
    [1, {
      id: 1,
      name: 'Community Garden Planner',
      description: 'Plan seasonal planting, coordinate watering, and track shared tools.',
      category: 'Web',
      isArchived: false,
    }],
    [2, {
      id: 2,
      name: 'Trail Journal',
      description: 'An offline notebook for short hikes and field observations.',
      category: 'Mobile',
      isArchived: false,
    }],
    [3, {
      id: 3,
      name: 'Pocket Weather Station',
      description: 'A completed prototype that records temperature and humidity.',
      category: 'Embedded',
      isArchived: true,
    }],
  ]);

  readonly workItems = new Map<number, WorkItemDto>([
    [1, {
      id: 1, projectId: 1, type: 'Task', title: 'Plan the spring planting schedule',
      description: 'Add sowing and transplant dates for the shared plots.',
      completionCriteria: 'Each plot has a planting date.',
      status: 'InProgress', priority: 'High',
    }],
    [2, {
      id: 2, projectId: 1, type: 'Bug', title: 'Watering reminders repeat after rescheduling',
      description: 'Move a reminder to another day and check both dates.',
      completionCriteria: 'Only the new reminder appears.',
      status: 'Open', priority: 'Medium',
    }],
    [3, {
      id: 3, projectId: 2, type: 'Task', title: 'Add example trail entries',
      description: null, completionCriteria: null, status: 'Done', priority: 'Low',
    }],
    [4, {
      id: 4, projectId: 3, type: 'Task', title: 'Calibrate the humidity sensor',
      description: null, completionCriteria: null, status: 'Done', priority: 'Medium',
    }],
  ]);

  nextProjectId = Math.max(0, ...this.projects.keys()) + 1;
  nextWorkItemId = Math.max(0, ...this.workItems.keys()) + 1;

  project(id: number): ProjectDto {
    const project = this.projects.get(id);
    if (!project) {
      throw demoError(404, 'Project not found.');
    }
    return project;
  }

  activeProject(id: number): ProjectDto {
    const project = this.project(id);
    if (project.isArchived) {
      throw demoError(409, 'Cannot modify an archived project.');
    }
    return project;
  }
}
