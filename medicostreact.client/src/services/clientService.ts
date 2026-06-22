import api from "./api";

import {
  CreateClientRequest,
} from "../types/client.types";

export const getClients = async () => {
  const response = await api.get(
    "/admin/client/list"
  );

  return response.data;
};

export const createClient = async (
  data: CreateClientRequest
) => {
  const response = await api.post(
    "/admin/client/create",
    data
  );

  return response.data;
};

export const updateClient = async (
  data: CreateClientRequest
) => {
  const response = await api.put(
    "/admin/client/update",
    data
  );

  return response.data;
};

export const deleteClient = async (
  id: string
) => {
  const response = await api.delete(
    `/admin/client/delete/${id}`
  );

  return response.data;
};