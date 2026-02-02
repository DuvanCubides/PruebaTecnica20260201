import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GeneralResponse } from '../Types/GeneralResponse';
import { GeneralResponseData } from '../Types/GeneralResponseData';
import { buildParams } from '../Utils/BuildParams';
import { GeneralParams } from '../Types/GeneralParams';
import { environment } from '../../environments/environment';

export interface SubjectVm {
  id: number;
  name: string;
  credits: number;
}

export interface Subject {
  name: string;
  credits: number;
}

export interface SubjectEdit extends Subject {
  id: number;
}

@Injectable({
  providedIn: 'root',
})
export class SubjectService {
  private api = `${environment.apiUrl}/subject`;
  private http = inject(HttpClient);

  getSubjects(params: GeneralParams): Observable<GeneralResponseData<SubjectVm>> {
    return this.http.get<GeneralResponseData<SubjectVm>>(this.api, {
      params: buildParams(params),
    });
  }

  createSubject(subject: Subject): Observable<GeneralResponse> {
    return this.http.post<GeneralResponse>(this.api, subject);
  }

  updateSubject(subject: SubjectEdit): Observable<GeneralResponse> {
    return this.http.put<GeneralResponse>(this.api, subject);
  }

  deleteSubject(id: number): Observable<GeneralResponse> {
    return this.http.delete<GeneralResponse>(this.api, { body: { id } });
  }
}
