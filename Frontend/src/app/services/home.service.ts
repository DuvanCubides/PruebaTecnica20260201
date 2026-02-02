import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GeneralResponseData } from '../Types/GeneralResponseData';
import { buildParams } from '../Utils/BuildParams';
import { PaginationParams } from '../Types/PaginationParams';
import { environment } from '../../environments/environment';

export interface StudentsVm {
  name: string;
  subject: string;
  date: string;
}

export interface StudentsParams extends PaginationParams {
  userId?: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class HomeService {
  private api = `${environment.apiUrl}/home`;
  private http = inject(HttpClient);

  getStudents(params: StudentsParams): Observable<GeneralResponseData<StudentsVm>> {
    return this.http.get<GeneralResponseData<StudentsVm>>(this.api, {
      params: buildParams(params),
    });
  }
}
