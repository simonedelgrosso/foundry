import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProjectRequest, ProjectDto, ProjectStatusFilter } from './project-contracts';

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

  create(request: CreateProjectRequest): Observable<ProjectDto> {
    return this.http.post<ProjectDto>(this.url, request);
  }
}
