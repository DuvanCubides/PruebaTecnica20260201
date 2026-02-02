import { PaginationParams } from './PaginationParams';

export interface GeneralParams extends PaginationParams {
  id?: number | null;
  isActive?: boolean | null;
}
