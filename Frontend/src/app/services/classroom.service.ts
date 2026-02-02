import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GeneralResponse } from '../Types/GeneralResponse';
import { GeneralResponseData } from '../Types/GeneralResponseData';
import { buildParams } from '../Utils/BuildParams';
import { GeneralParams } from '../Types/GeneralParams';
import { environment } from '../../environments/environment';

export interface ClassroomVm {
  id: number;
  studentName: string;
  subjectName: string;
  teacherName: string;
}

export interface Classroom {
  classId: number;
  studentId: number;
}

export interface ClassroomParams extends GeneralParams {
  userId: string;
}

export interface ClassroomEdit extends Classroom {
  id: number;
}

@Injectable({
  providedIn: 'root',
})
export class ClassroomService {
  private api = `${environment.apiUrl}/classroom`;
  private http = inject(HttpClient);

  getClassrooms(params: ClassroomParams): Observable<GeneralResponseData<ClassroomVm>> {
    return this.http.get<GeneralResponseData<ClassroomVm>>(this.api, {
      params: buildParams(params),
    });
  }

  createClassroom(classroom: Classroom): Observable<GeneralResponse> {
    return this.http.post<GeneralResponse>(this.api, classroom);
  }

  updateClassroom(classroom: ClassroomEdit): Observable<GeneralResponse> {
    return this.http.put<GeneralResponse>(this.api, classroom);
  }

  deleteClassroom(id: number): Observable<GeneralResponse> {
    return this.http.delete<GeneralResponse>(this.api, { body: { id } });
  }
}
