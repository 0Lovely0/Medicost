import api from "./api";
import { LoginPayload, LoginResponse } from "../types/auth";

export const adminLogin = async (
  payload: LoginPayload
): Promise<LoginResponse> => {
  const response = await api.post<LoginResponse>(
    "/auth/admin-login",
    payload
  );

  return response.data;
};