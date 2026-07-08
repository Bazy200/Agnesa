export interface IPagedResult<T> {
  items: T[];
  totalCount: number;
  pagesCount: number;
  currentPage: number;
  perPage: number;
}
