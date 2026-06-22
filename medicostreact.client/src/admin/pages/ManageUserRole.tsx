import { useEffect, useState } from "react";
import {
  Plus,
  Pencil,
  Trash2,
  Search,
  X,
} from "lucide-react";

import {
  getRoles,
  createRole,
  updateRole,
  deleteRole,
} from "../../services/userRoleService";

import {
  UserRole,
  CreateUserRoleRequest,
} from "../../types/userRole.types";

const ManageUserRole = () => {
  const roleOptions = [
    "Hospital",
    "Clinical Lab",
    "Diagnostic Centre",
    "Doctor with Own Clinic",
    "Treatment Cost Packages",
    "Ambulance",
    "Health Care At Home",
    "Hospice",
    "Health Insurance",
    "Free Treatment / Health Services",
    "Doctor E-Consult",
  ];

  const pageOptions = [
    "Client Dashboard",
    "Document Upload",
    "Manage Profile",
    "Add Service Category",
    "Add Service",
    "Manage Service",
    "Manage Package",
  ];

  const [roles, setRoles] = useState<UserRole[]>([]);
  const [filteredRoles, setFilteredRoles] = useState<UserRole[]>([]);
  const [loading, setLoading] = useState(false);
  const [search, setSearch] = useState("");
  const [showModal, setShowModal] = useState(false);
  const [editingRole, setEditingRole] = useState<UserRole | null>(null);

  const [formData, setFormData] = useState({
    roleId: "",
    roleName: "",
    pageIds: [] as string[],
    staffId: "",
    roleSession: "2025-26",
  });

  const fetchRoles = async () => {
    try {
      setLoading(true);
      const response = await getRoles();
      const data = response?.data || [];
      setRoles(data);
      setFilteredRoles(data);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchRoles();
  }, []);

  useEffect(() => {
    const filtered = roles.filter((role) =>
      role.roleName?.toLowerCase().includes(search.toLowerCase())
    );
    setFilteredRoles(filtered);
  }, [search, roles]);

  const resetForm = () => {
    setEditingRole(null);
    setFormData({
      roleId: "",
      roleName: "",
      pageIds: [],
      staffId: "",
      roleSession: "2025-26",
    });
  };

  const handleOpenCreate = () => {
    resetForm();
    setShowModal(true);
  };

  const handleEdit = (role: UserRole) => {
    setEditingRole(role);
    setFormData({
      roleId: role.roleId,
      roleName: role.roleName,
      // Fallback to empty array if backend role doesn't have pageIds yet
      pageIds: role.pageIds || [], 
      staffId: role.staffId || "",
      roleSession: role.roleSession || "2025-26",
    });
    setShowModal(true);
  };

 const handleSubmit = async () => {
  try {
    if (!formData.roleName.trim()) {
      alert("Role name is required");
      return;
    }

    // Construct the payload to match the backend's expected wrapper structure
    const payload = {
      request: {
        roleId: formData.roleId,
        roleName: formData.roleName,
        // Fix 1: Convert the array into a comma-separated string
        pageIds: formData.pageIds.join(","), 
        staffId: formData.staffId,
        roleSession: formData.roleSession,
      }
    };

    if (editingRole) {
      await updateRole(payload);
    } else {
      await createRole(payload);
    }

    setShowModal(false);
    resetForm();
    fetchRoles();
  } catch (error) {
    console.error(error);
    alert("Something went wrong");
  }
};
  return (
    <div className="p-6 bg-[var(--color-background)] min-h-screen">
      {/* Header */}
      <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4 mb-6">
        <div>
          <h1 className="text-2xl font-bold text-[var(--color-text-primary)]">
            Manage Roles
          </h1>
          <p className="text-[var(--color-text-secondary)]">
            Create and manage healthcare categories.
          </p>
        </div>

        <button
          onClick={handleOpenCreate}
          className="flex items-center gap-2 px-4 py-3 rounded-lg bg-[var(--color-brand-red)] text-white hover:opacity-90"
        >
          <Plus size={18} />
          Add Role
        </button>
      </div>

      {/* Search */}
      <div className="bg-white rounded-xl border shadow-sm p-4 mb-5">
        <div className="relative max-w-md">
          <Search
            size={18}
            className="absolute left-3 top-3.5 text-gray-400"
          />
          <input
            type="text"
            placeholder="Search role..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full pl-10 pr-4 py-3 border rounded-lg outline-none focus:ring-2 focus:ring-[var(--color-brand-red)]"
          />
        </div>
      </div>

      {/* Table */}
      <div className="bg-white rounded-xl border shadow-sm overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="bg-[var(--color-brand-navy)] text-white">
              <th className="p-4 text-left">Role ID</th>
              <th className="p-4 text-left">Role Name</th>
              <th className="p-4 text-left">Actions</th>
            </tr>
          </thead>

          <tbody>
            {loading ? (
              <tr>
                <td colSpan={3} className="text-center p-8">
                  Loading...
                </td>
              </tr>
            ) : filteredRoles.length === 0 ? (
              <tr>
                <td colSpan={3} className="text-center p-8">
                  No roles found
                </td>
              </tr>
            ) : (
              filteredRoles.map((role) => (
                <tr
                  key={role.roleId}
                  className="border-b hover:bg-gray-50"
                >
                  <td className="p-4">{role.roleId}</td>
                  <td className="p-4 font-medium">{role.roleName}</td>
                  <td className="p-4">
                    <div className="flex gap-3">
                      <button
                        onClick={() => handleEdit(role)}
                        className="text-blue-600"
                      >
                        <Pencil size={18} />
                      </button>

                      <button
                        onClick={() => handleDelete(role.roleId)}
                        className="text-red-600"
                      >
                        <Trash2 size={18} />
                      </button>
                    </div>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black/40 flex items-center justify-center z-50">
          <div className="bg-white rounded-xl w-full max-w-md p-6">
            <div className="flex items-center justify-between mb-5">
              <h2 className="text-xl font-semibold">
                {editingRole ? "Edit Role" : "Add Role"}
              </h2>
              <button onClick={() => setShowModal(false)}>
                <X size={20} />
              </button>
            </div>

            <div className="space-y-4">
              <div>
                <label className="block mb-2 text-sm font-medium">
                  Role Type *
                </label>
                <select
                  name="roleName"
                  value={formData.roleName}
                  onChange={(e) =>
                    setFormData((prev) => ({
                      ...prev,
                      roleName: e.target.value,
                    }))
                  }
                  className="w-full border rounded-lg p-3"
                >
                  <option value="">Select Role</option>
                  {roleOptions.map((role) => (
                    <option key={role} value={role}>
                      {role}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block mb-3 text-sm font-medium">
                  Select Pages *
                </label>
                <div className="grid grid-cols-2 gap-2">
                  {pageOptions.map((page) => (
                    <label key={page} className="flex items-center gap-2">
                      <input
                        type="checkbox"
                        checked={formData.pageIds.includes(page)}
                        onChange={(e) => {
                          if (e.target.checked) {
                            setFormData((prev) => ({
                              ...prev,
                              pageIds: [...prev.pageIds, page],
                            }));
                          } else {
                            setFormData((prev) => ({
                              ...prev,
                              pageIds: prev.pageIds.filter((p) => p !== page),
                            }));
                          }
                        }}
                      />
                      <span className="text-sm">{page}</span>
                    </label>
                  ))}
                </div>
              </div>

              <div className="flex justify-end gap-3 mt-6">
                <button
                  onClick={() => setShowModal(false)}
                  className="px-4 py-2 border rounded-lg"
                >
                  Cancel
                </button>
                <button
                  onClick={handleSubmit}
                  className="px-4 py-2 bg-[var(--color-brand-red)] text-white rounded-lg"
                >
                  {editingRole ? "Update" : "Create"}
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default ManageUserRole;