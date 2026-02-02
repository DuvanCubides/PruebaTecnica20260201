import { HttpParams } from '@angular/common/http';
import { GeneralParams } from '../Types/GeneralParams';

export function buildParams(params: GeneralParams): HttpParams {
  let httpParams = new HttpParams();

  Object.entries(params).forEach(([key, value]) => {
    if (value !== null && value !== undefined) {
      httpParams = httpParams.set(key, value.toString());
    }
  });

  return httpParams;
}
