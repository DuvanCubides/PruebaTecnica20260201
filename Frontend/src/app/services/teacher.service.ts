import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GeneralResponse } from '../Types/GeneralResponse';
import { GeneralResponseData } from '../Types/GeneralResponseData';
import { GeneralParams } from '../Types/GeneralParams';
import { buildParams } from '../Utils/BuildParams';
import { environment } from '../../environments/environment';

export interface TeacherVm {
  id: number;
  name: string;
  lastName: string;
  email: string;
  speciality: string;
}

export interface Teacher {
  name: string;
  lastName: string;
  email: string;
  speciality: string;
}

export interface TeacherEdit extends Teacher {
  id: number;
}

@Injectable({
  providedIn: 'root',
})
export class TeacherService {
  private api = `${environment.apiUrl}/teacher`;
  private http = inject(HttpClient);

  getTeachers(params: GeneralParams): Observable<GeneralResponseData<TeacherVm>> {
    return this.http.get<GeneralResponseData<TeacherVm>>(this.api, {
      params: buildParams(params),
    });
  }

  createTeacher(teacher: Teacher): Observable<GeneralResponse> {
    return this.http.post<GeneralResponse>(this.api, teacher);
  }

  updateTeacher(teacher: TeacherEdit): Observable<GeneralResponse> {
    return this.http.put<GeneralResponse>(this.api, teacher);
  }

  deleteTeacher(id: number): Observable<GeneralResponse> {
    return this.http.delete<GeneralResponse>(this.api, { body: { id } });
  }
}
