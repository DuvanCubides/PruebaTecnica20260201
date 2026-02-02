import { GeneralResponse } from './GeneralResponse';

export interface GeneralResponseData<T> extends GeneralResponse {
  data: PaginationVm<T>;
}

export interface PaginationVm<T> {
  count: number;
  pageIndex: number;
  pageSize: number;
  data: T[];
  pageCount: number;
}
