export interface UserRole {
  roleId: string;
  roleName: string;
  roleStatus: string;
}

export interface CreateUserRoleRequest {
  roleId?: string;
  roleName: string;
  pageIds: string;
  staffId: string;
  roleSession: string;
  roleStatus: string;
}

export interface UserRoleResponse {
  success: boolean;
  data: UserRole[];
}