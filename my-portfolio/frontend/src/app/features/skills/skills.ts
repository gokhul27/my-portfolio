import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateSkillRequest, Skill, UpdateSkillRequest } from '../../shared/models/skill.model';

@Service()
export class Skills {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/skills`;

  getAll(): Observable<Skill[]> {
    return this.httpClient.get<Skill[]>(this.baseUrl);
  }

  create(request: CreateSkillRequest): Observable<Skill> {
    return this.httpClient.post<Skill>(this.baseUrl, request);
  }

  update(request: UpdateSkillRequest): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${request.id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${id}`);
  }
}
