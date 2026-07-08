export interface IAuditLogSearch {
  page: number;
  perPage: number;
  userEmail?: string;
  useCaseName?: string;
  dateFrom?: string;
  dateTo?: string;
}
