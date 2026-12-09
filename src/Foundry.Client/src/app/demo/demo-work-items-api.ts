import { Injectable, inject } from '@angular/core';
import {
  UpdateWorkItem,
  WorkItemDetails,
  WorkItemDto,
  WorkItemPriority,
  WorkItemStatus,
} from '../projects/work-items/work-item-contracts';
import { WorkItemsApi } from '../projects/work-items/work-items-api';
import { DemoData, demoError, demoOperation } from './demo-data';

function normalizeDetails<T extends WorkItemDetails>(request: T): T {
  return {
    ...request,
    title: request.title.trim(),
    description: request.description?.trim() ? request.description : null,
    completionCriteria: request.completionCriteria?.trim() ? request.completionCriteria : null,
  };
}

@Injectable()
export class DemoWorkItemsApi implements Pick<WorkItemsApi, keyof WorkItemsApi> {
  private readonly data = inject(DemoData);

  list(projectId: number, status: WorkItemStatus | '', priority: WorkItemPriority | '') {
    return demoOperation(() => {
      this.data.project(projectId);
      return Array.from(this.data.workItems.values())
        .filter((item) => item.projectId === projectId &&
          (!status || item.status === status) && (!priority || item.priority === priority))
        .map((item) => ({ ...item }));
    });
  }

  create(projectId: number, request: WorkItemDetails) {
    return demoOperation(() => {
      this.data.activeProject(projectId);
      const item: WorkItemDto = {
        ...normalizeDetails(request),
        id: this.data.nextWorkItemId++,
        projectId,
        status: 'Open',
      };
      this.data.workItems.set(item.id, item);
      return { ...item };
    });
  }

  update(projectId: number, id: number, request: UpdateWorkItem) {
    return demoOperation(() => {
      this.editableItem(projectId, id);
      const item = { ...normalizeDetails(request), id, projectId };
      this.data.workItems.set(id, item);
      return { ...item };
    });
  }

  delete(projectId: number, id: number) {
    return demoOperation(() => {
      this.editableItem(projectId, id);
      this.data.workItems.delete(id);
    });
  }

  private editableItem(projectId: number, id: number): void {
    const project = this.data.project(projectId);
    if (this.data.workItems.get(id)?.projectId !== projectId) {
      throw demoError(404, 'Work item not found.');
    }
    if (project.isArchived) {
      throw demoError(409, 'Cannot modify work items in an archived project.');
    }
  }
}
