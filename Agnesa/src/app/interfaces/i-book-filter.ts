export interface IBookFilter {
  keyword: string;
  category: string;
  publisher: string;
  rating: number | null;
  priceFrom: number | null;
  priceTo: number | null;
  isDiscounted: boolean;
  sortBy: string;
  page: number;
  perPage: number;
}

export const DEFAULT_FILTER: IBookFilter = {
  keyword: '',
  category: '',
  publisher: '',
  rating: null,
  priceFrom: null,
  priceTo: null,
  isDiscounted: false,
  sortBy: '',
  page: 1,
  perPage: 10,
};
