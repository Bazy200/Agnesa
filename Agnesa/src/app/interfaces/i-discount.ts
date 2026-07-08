export interface IDiscount {
  id: number;
  percentage: number;
  dateFrom: string;
  dateTo: string;
  book: string;
  discountName: string;
}
