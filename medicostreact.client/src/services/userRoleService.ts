import api from "./api";
import {
  CreateUserRoleRequest,
} from "../types/userRole.types";

export const getRoles = async () => {
  const response = await api.get("/admin/role/list");
  return response.data;
};

export const createRole = async (
  data: CreateUserRoleRequest
) => {
  const response = await api.post(
    "/admin/role/create",
    data
  );

  return response.data;
};

export const updateRole = async (
  data: CreateUserRoleRequest
) => {
  const response = await api.put(
    "/admin/role/update",
    data
  );

  return response.data;
};

export const deleteRole = async (
  id: string
) => {
  const response = await api.delete(
    `/admin/role/delete/${id}`
  );

  return response.data;
};