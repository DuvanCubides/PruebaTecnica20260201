import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GeneralResponse } from '../Types/GeneralResponse';
import { GeneralResponseData } from '../Types/GeneralResponseData';
import { GeneralParams } from '../Types/GeneralParams';
import { buildParams } from '../Utils/BuildParams';
import { environment } from '../../environments/environment';

export interface ClasseVm {
  id: number;
  teacherId: number;
  teacherName: string;
  subjectId: number;
  subjectName: string;
}

export interface Classe {
  subjectId: number;
  teacherId: number;
}

export interface ClasseEdit extends Classe {
  id: number;
}

@Injectable({
  providedIn: 'root',
})
export class ClassService {
  private api = `${environment.apiUrl}/class`;
  private http = inject(HttpClient);

  getClasses(params: GeneralParams): Observable<GeneralResponseData<ClasseVm>> {
    return this.http.get<GeneralResponseData<ClasseVm>>(this.api, {
      params: buildParams(params),
    });
  }

  createClass(classData: Classe): Observable<GeneralResponse> {
    return this.http.post<GeneralResponse>(this.api, classData);
  }

  updateClass(classData: ClasseEdit): Observable<GeneralResponse> {
    return this.http.put<GeneralResponse>(this.api, classData);
  }

  deleteClass(id: number): Observable<GeneralResponse> {
    return this.http.delete<GeneralResponse>(this.api, { body: { id } });
  }
}
