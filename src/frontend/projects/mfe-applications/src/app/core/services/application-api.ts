import { Service, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_BASE_URL = 'https://localhost:44300/api/applications';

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
  data: unknown;
}

@Service()
export class ApplicationApi {
  private http = inject(HttpClient);

  getApplications(status?: string, page = 1, pageSize = 20): Observable<ApplicationsListDto> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    if (status) {
      params = params.set('status', status);
    }

    return this.http.get<ApplicationsListDto>(API_BASE_URL, { params });
  }

  getApplication(id: string): Observable<ApplicationDto> {
    return this.http.get<ApplicationDto>(`${API_BASE_URL}/${id}`);
  }

  getTransitions(id: string): Observable<AvailableTransitionsDto> {
    return this.http.get<AvailableTransitionsDto>(`${API_BASE_URL}/${id}/transitions`);
  }

  getEvents(id: string): Observable<ApplicationEventsDto> {
    return this.http.get<ApplicationEventsDto>(`${API_BASE_URL}/${id}/events`);
  }

  createApplication(applicantName: string, applicationType: string): Observable<unknown> {
    return this.http.post(API_BASE_URL, { applicantName, applicationType });
  }

  submitApplication(id: string): Observable<unknown> {
    return this.http.post(`${API_BASE_URL}/${id}/submit`, {});
  }

  startReview(id: string): Observable<unknown> {
    return this.http.post(`${API_BASE_URL}/${id}/start-review`, {});
  }

  approveApplication(id: string): Observable<unknown> {
    return this.http.post(`${API_BASE_URL}/${id}/approve`, {});
  }

  rejectApplication(id: string, reason: string): Observable<unknown> {
    return this.http.post(`${API_BASE_URL}/${id}/reject`, { reason });
  }
}
