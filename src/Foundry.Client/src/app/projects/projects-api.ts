import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ProjectDetails, ProjectDto, ProjectStatusFilter } from './project-contracts';

@Injectable({ providedIn: 'root' })
export class ProjectsApi {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/projects';

  list(status: ProjectStatusFilter): Observable<ProjectDto[]> {
    return this.http.get<ProjectDto[]>(this.url, { params: { status } });
  }

  getById(id: number): Observable<ProjectDto> {
    return this.http.get<ProjectDto>(`${this.url}/${id}`);
  }

  create(request: ProjectDetails): Observable<ProjectDto> {
    return this.http.post<ProjectDto>(this.url, request);
  }

  update(id: number, request: ProjectDetails): Observable<ProjectDto> {
    return this.http.put<ProjectDto>(`${this.url}/${id}`, request);
  }

  archive(id: number): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/archive`, null);
  }

  restore(id: number): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/restore`, null);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
