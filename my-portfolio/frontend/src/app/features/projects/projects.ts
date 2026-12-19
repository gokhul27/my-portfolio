import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateProjectRequest, Project, UpdateProjectRequest } from '../../shared/models/project.model';

@Service()
export class Projects {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/projects`;

  getAll(featuredOnly = false): Observable<Project[]> {
    return this.httpClient.get<Project[]>(this.baseUrl, {
      params: featuredOnly ? { featuredOnly: 'true' } : {},
    });
  }

  getById(id: number): Observable<Project> {
    return this.httpClient.get<Project>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateProjectRequest): Observable<Project> {
    return this.httpClient.post<Project>(this.baseUrl, request);
  }

  update(request: UpdateProjectRequest): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${request.id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${id}`);
  }
}
