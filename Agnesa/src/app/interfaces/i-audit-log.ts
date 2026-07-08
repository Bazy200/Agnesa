export interface IAuditLog {
  id: number;
  userEmail: string;
  useCaseId: string;
  useCaseName: string;
  executedAt: string;
  isAuthorized: boolean;
  isSuccessful: boolean;
  exceptionType: string | null;
  exceptionMessage: string | null;
}
