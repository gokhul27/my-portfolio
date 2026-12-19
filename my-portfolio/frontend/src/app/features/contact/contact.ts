import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ContactMessage, SubmitContactMessageRequest } from '../../shared/models/contact-message.model';

@Service()
export class Contact {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/contact`;

  submit(request: SubmitContactMessageRequest): Observable<void> {
    return this.httpClient.post<void>(this.baseUrl, request);
  }

  getAll(): Observable<ContactMessage[]> {
    return this.httpClient.get<ContactMessage[]>(this.baseUrl);
  }
}
