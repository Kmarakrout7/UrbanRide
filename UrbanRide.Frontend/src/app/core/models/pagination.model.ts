
export interface PagedResultDTO<T> {
  page: number;
  pageSize: number;
  total: number;
  totalPages: number;
  data: T[];
}

export interface PaginationParams {
  page: number;
  pageSize: number;
}
