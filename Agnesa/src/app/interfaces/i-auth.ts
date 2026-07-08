export interface ILoginRequest {
  email: string;
  password: string;
}

export interface IRegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phone: string;
  address: string;
  cityId: number;
}

export interface ILoginResponse {
  token: string;
  refreshToken: string;
}

export interface IValidationError {
  error: string;
  property: string;
}
