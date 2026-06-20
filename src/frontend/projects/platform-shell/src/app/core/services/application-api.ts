import { Service, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ApplicationDto {
  id: string;
  applicantName: string;
  applicationType: string;
  status: string;
  version: number;
  createdAt: string;
  submittedAt?: string;
  submittedBy?: string;
  reviewerId?: string;
  approvedBy?: string;
  rejectedBy?: string;
  rejectionReason?: string;
}

export interface ApplicationsListDto {
  items: ApplicationSummaryDto[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface ApplicationSummaryDto {
  id: string;
  applicantName: string;
  applicationType: string;
  status: string;
  createdAt: string;
  submittedAt?: string;
}

export interface AvailableTransitionsDto {
  applicationId: string;
  currentStatus: string;
  isTerminal: boolean;
  availableActions: TransitionDto[];
}

export interface TransitionDto {
  action: string;
  targetStatus: string;
  requiredRole?: string;
}

export interface ApplicationEventsDto {
  applicationId: string;
  events: ApplicationEventDto[];
}

export interface ApplicationEventDto {
  version: number;
  eventType: string;
  occurredOn: string;
  data: any;
}

@Service()
export class ApplicationApi {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/api/applications`;

  getApplications(status?: string, page = 1, pageSize = 20): Observable<ApplicationsListDto> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (status) {
      params = params.set('status', status);
    }

    return this.http.get<ApplicationsListDto>(this.baseUrl, { params });
  }

  getApplication(id: string): Observable<ApplicationDto> {
    return this.http.get<ApplicationDto>(`${this.baseUrl}/${id}`);
  }

  getTransitions(id: string): Observable<AvailableTransitionsDto> {
    return this.http.get<AvailableTransitionsDto>(`${this.baseUrl}/${id}/transitions`);
  }

  getEvents(id: string): Observable<ApplicationEventsDto> {
    return this.http.get<ApplicationEventsDto>(`${this.baseUrl}/${id}/events`);
  }

  createApplication(applicantName: string, applicationType: string): Observable<any> {
    return this.http.post(this.baseUrl, { applicantName, applicationType });
  }

  submitApplication(id: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/${id}/submit`, {});
  }

  startReview(id: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/${id}/start-review`, {});
  }

  approveApplication(id: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/${id}/approve`, {});
  }

  rejectApplication(id: string, reason: string): Observable<any> {
    return this.http.post(`${this.baseUrl}/${id}/reject`, { reason });
  }
}
