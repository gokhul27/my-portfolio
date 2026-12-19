import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateExperienceRequest, Experience as ExperienceModel, UpdateExperienceRequest } from '../../shared/models/experience.model';

@Service()
export class Experience {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/experiences`;

  getAll(): Observable<ExperienceModel[]> {
    return this.httpClient.get<ExperienceModel[]>(this.baseUrl);
  }

  create(request: CreateExperienceRequest): Observable<ExperienceModel> {
    return this.httpClient.post<ExperienceModel>(this.baseUrl, request);
  }

  update(request: UpdateExperienceRequest): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${request.id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${id}`);
  }
}
