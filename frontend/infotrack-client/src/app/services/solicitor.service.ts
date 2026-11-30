import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  SearchResultDto,
  SearchHistorySummaryDto
} from '../models/solicitor.model';

@Injectable({ providedIn: 'root' })
export class SolicitorService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  getDefaultLocations(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/solicitors/locations`);
  }

  search(locations: string[]): Observable<SearchResultDto> {
    return this.http.post<SearchResultDto>(`${this.base}/solicitors/search`, { locations });
  }

  getHistory(): Observable<SearchHistorySummaryDto[]> {
    return this.http.get<SearchHistorySummaryDto[]>(`${this.base}/solicitors/history`);
  }

  getHistoryById(id: number): Observable<SearchResultDto> {
    return this.http.get<SearchResultDto>(`${this.base}/solicitors/history/${id}`);
  }
}
