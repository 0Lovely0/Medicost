export interface LoginPayload {
  username: string;
  password: string;
  type: "Admin" | "SuperAdmin";
  rememberMe: boolean;
}

export interface LoginResponse {
  success: boolean;
  token: string;
  data: {
    username: string;
    type: string;
    currentSession: string;
    currentSessionId: string;
    hospitalId: number | null;
    clientId: number | null;
  };
}