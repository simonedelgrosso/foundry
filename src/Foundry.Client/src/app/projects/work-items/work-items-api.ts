import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import {
  UpdateWorkItem,
  WorkItemDetails,
  WorkItemDto,
  WorkItemPriority,
  WorkItemStatus,
} from './work-item-contracts';

@Injectable({ providedIn: 'root' })
export class WorkItemsApi {
  private readonly http = inject(HttpClient);

  list(projectId: number, status: WorkItemStatus | '', priority: WorkItemPriority | '') {
    let params = new HttpParams();
    if (status) {
      params = params.set('status', status);
    }
    if (priority) {
      params = params.set('priority', priority);
    }
    return this.http.get<WorkItemDto[]>(this.url(projectId), { params });
  }

  create(projectId: number, request: WorkItemDetails) {
    return this.http.post<WorkItemDto>(this.url(projectId), request);
  }

  update(projectId: number, id: number, request: UpdateWorkItem) {
    return this.http.put<WorkItemDto>(this.url(projectId, id), request);
  }

  delete(projectId: number, id: number) {
    return this.http.delete<void>(this.url(projectId, id));
  }

  private url(projectId: number, id?: number): string {
    const collection = `/api/projects/${projectId}/work-items`;
    return id === undefined ? collection : `${collection}/${id}`;
  }
}
