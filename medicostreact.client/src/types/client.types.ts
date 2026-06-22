export interface Client {
  clientId: string;
  clientRole: string;
  fullName: string;
  email: string;
  mobile: string;
  country: string;
  state: string;
  city: string;
  address: string;
  isFranchise: string;
  postalCode: string;
  isVerified: string;
}

export interface CreateClientRequest {
  clientId?: string;
  clientRole: string;
  fullName: string;
  email: string;
  mobile: string;
  password: string;
  passwordHash: string;
  passwordSalt: string;
  country: string;
  state: string;
  city: string;
  address: string;
  isFranchise: string;
  postalCode: string;

  roleField1: string;
  roleField2: string;
  roleField3: string;
  roleField4: string;
  roleField5: string;
  roleField6: string;
  roleField7: string;
  roleField8: string;
  roleField9: string;
  roleField10: string;
}

export interface ClientListResponse {
  success: boolean;
  data: Client[];
}