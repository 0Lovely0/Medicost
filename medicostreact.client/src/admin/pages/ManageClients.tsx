import React, { useEffect, useState } from "react";
import { 
  Plus, 
  Pencil, 
  Trash2, 
  Search, 
  X, 
  User, 
  Mail, 
  Phone, 
  MapPin, 
  ShieldCheck, 
  Globe
} from "lucide-react";

import {
  getClients,
  createClient,
  updateClient,
  deleteClient,
} from "../../services/clientService";

import {
  Client,
  CreateClientRequest,
} from "../../types/client.types";

const emptyForm: CreateClientRequest = {
  clientId: "",
  clientRole: "",
  fullName: "",
  email: "",
  mobile: "",
  password: "",
  passwordHash: "",
  passwordSalt: "",
  country: "",
  state: "",
  city: "",
  address: "",
  isFranchise: "false",
  postalCode: "",
  roleField1: "",
  roleField2: "",
  roleField3: "",
  roleField4: "",
  roleField5: "",
  roleField6: "",
  roleField7: "",
  roleField8: "",
  roleField9: "",
  roleField10: "",
};

const ManageClients: React.FC = () => {
  const [clients, setClients] = useState<Client[]>([]);
  const [filteredClients, setFilteredClients] = useState<Client[]>([]);
  const [searchQuery, setSearchQuery] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);
  const [saving, setSaving] = useState<boolean>(false);
  const [error, setError] = useState<string>("");

  const [isModalOpen, setIsModalOpen] = useState<boolean>(false);
  const [editMode, setEditMode] = useState<boolean>(false);
  const [form, setForm] = useState<CreateClientRequest>(emptyForm);

  const fetchClients = async () => {
    try {
      setLoading(true);
      setError("");
      const res = await getClients();
      const data = res?.data || [];
      setClients(data);
      setFilteredClients(data);
    } catch (err: any) {
      setError(err?.message || "Failed to fetch clients");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchClients();
  }, []);

  // Client-side quick search filtering
  useEffect(() => {
    const query = searchQuery.toLowerCase().trim();
    if (!query) {
      setFilteredClients(clients);
    } else {
      const filtered = clients.filter(
        (c) =>
          c.fullName?.toLowerCase().includes(query) ||
          c.email?.toLowerCase().includes(query) ||
          c.mobile?.toLowerCase().includes(query) ||
          c.clientRole?.toLowerCase().includes(query) ||
          c.city?.toLowerCase().includes(query)
      );
      setFilteredClients(filtered);
    }
  }, [searchQuery, clients]);

  const openCreateModal = () => {
    setForm(emptyForm);
    setEditMode(false);
    setIsModalOpen(true);
  };

  const openEditModal = (client: Client) => {
    setForm({
      ...emptyForm,
      clientId: client.clientId,
      clientRole: client.clientRole || "",
      fullName: client.fullName || "",
      email: client.email || "",
      mobile: client.mobile || "",
      country: client.country || "",
      state: client.state || "",
      city: client.city || "",
      address: client.address || "",
      isFranchise: client.isFranchise || "false",
      postalCode: client.postalCode || "",
    });

    setEditMode(true);
    setIsModalOpen(true);
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>
  ) => {
    setForm({
      ...form,
      [e.target.name]: e.target.value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSaving(true);

      if (editMode) {
        await updateClient(form);
      } else {
        await createClient(form);
      }

      setIsModalOpen(false);
      setForm(emptyForm);
      fetchClients();
    } catch (err: any) {
      alert(err?.message || "Failed to save client");
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (id: string) => {
    const confirm = window.confirm("Are you sure you want to delete this client?");
    if (!confirm) return;

    try {
      await deleteClient(id);
      fetchClients();
    } catch (err: any) {
      alert(err?.message || "Delete failed");
    }
  };

  return (
    <div className="p-1 bg-gray-50 min-h-screen font-sans">
      {/* Header View Block */}
      <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4 mb-6">
        <div>
          <h1 className="text-2xl font-bold text-gray-900 tracking-tight">
            Manage Clients
          </h1>
          <p className="text-sm text-gray-500 mt-1">
            Configure profiles, account credentials, and deployment locations.
          </p>
        </div>

        <button
          onClick={openCreateModal}
          className="flex items-center justify-center gap-2 px-4 py-2.5 rounded-lg bg-red-600 text-white font-medium text-sm hover:bg-red-700 transition shadow-sm"
        >
          <Plus size={18} />
          Create Client
        </button>
      </div>

      {/* Action Filters Panel */}
      <div className="bg-white rounded-xl border border-gray-200 p-4 mb-6 shadow-sm">
        <div className="relative max-w-md">
          <Search size={18} className="absolute left-3.5 top-3.5 text-gray-400" />
          <input
            type="text"
            placeholder="Search by name, email, role, city..."
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            className="w-full pl-10 pr-4 py-2.5 border border-gray-300 rounded-lg outline-none text-sm focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
          />
        </div>
      </div>

      {/* Error Message Box */}
      {error && (
        <div className="p-4 mb-6 text-sm text-red-700 bg-red-50 border border-red-200 rounded-lg">
          {error}
        </div>
      )}

      {/* Table Data Matrix */}
      <div className="bg-white rounded-xl border border-gray-200 shadow-sm overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-[var(--color-brand-navy)] text-white text-xs font-semibold uppercase tracking-wider">
                <th className="p-4">Name</th>
                <th className="p-4">Email</th>
                <th className="p-4">Mobile</th>
                <th className="p-4">Role</th>
                <th className="p-4">City</th>
                <th className="p-4">Country</th>
                <th className="p-4 text-center">Actions</th>
              </tr>
            </thead>

            <tbody className="divide-y divide-gray-100 text-sm text-gray-700">
              {loading ? (
                <tr>
                  <td colSpan={7} className="text-center py-12 text-gray-400 font-medium">
                    <div className="flex items-center justify-center gap-2">
                      <span className="w-5 h-5 border-2 border-red-600 border-t-transparent rounded-full animate-spin" />
                      Loading clients catalog...
                    </div>
                  </td>
                </tr>
              ) : filteredClients.length === 0 ? (
                <tr>
                  <td colSpan={7} className="text-center py-12 text-gray-400">
                    No active clients found matching criteria.
                  </td>
                </tr>
              ) : (
                filteredClients.map((c) => (
                  <tr key={c.clientId} className="hover:bg-gray-50/70 transition">
                    <td className="p-4 font-medium text-gray-900">{c.fullName}</td>
                    <td className="p-4 text-gray-600">{c.email}</td>
                    <td className="p-4 text-gray-600">{c.mobile}</td>
                    <td className="p-4">
                      <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-slate-100 text-slate-800 border border-slate-200">
                        {c.clientRole || "Unassigned"}
                      </span>
                    </td>
                    <td className="p-4 text-gray-600">{c.city || "—"}</td>
                    <td className="p-4 text-gray-600">{c.country || "—"}</td>
                    <td className="p-4">
                      <div className="flex items-center justify-center gap-3">
                        <button
                          onClick={() => openEditModal(c)}
                          className="p-1 text-blue-600 hover:text-blue-800 hover:bg-blue-50 rounded transition"
                          title="Edit Profile"
                        >
                          <Pencil size={16} />
                        </button>
                        <button
                          onClick={() => handleDelete(c.clientId)}
                          className="p-1 text-red-600 hover:text-red-800 hover:bg-red-50 rounded transition"
                          title="Delete Client"
                        >
                          <Trash2 size={16} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* Structured Multi-Column Modal Drawer */}
      {isModalOpen && (
        <div className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4 overflow-y-auto">
          <div className="bg-white rounded-xl w-full max-w-3xl shadow-xl border border-gray-100 flex flex-col my-auto max-h-[90vh]">
            {/* Modal Header */}
            <div className="flex items-center justify-between p-5 border-b border-gray-100">
              <h2 className="text-lg font-bold text-gray-900">
                {editMode ? "Modify Client Record" : "Register New Client"}
              </h2>
              <button 
                onClick={() => setIsModalOpen(false)}
                className="p-1 rounded-lg text-gray-400 hover:bg-gray-100 hover:text-gray-600 transition"
              >
                <X size={20} />
              </button>
            </div>

            {/* Modal Form Submission Pipeline */}
            <form onSubmit={handleSubmit} className="overflow-y-auto flex-1 p-6 space-y-6">
              
              {/* Grid Set 1: Core Information Mapping */}
              <div>
                <h3 className="text-xs font-bold uppercase tracking-wider text-red-600 mb-3 flex items-center gap-1.5">
                  <User size={14} /> Profile Essentials
                </h3>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <div>
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Full Name *</label>
                    <input
                      required
                      type="text"
                      name="fullName"
                      value={form.fullName}
                      onChange={handleChange}
                      placeholder="Jane Doe"
                      className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                    />
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Email Coordinates *</label>
                    <div className="relative">
                      <Mail size={16} className="absolute left-3 top-3.5 text-gray-400" />
                      <input
                        required
                        type="email"
                        name="email"
                        value={form.email}
                        onChange={handleChange}
                        placeholder="example@domain.com"
                        className="w-full pl-9 pr-3 p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                      />
                    </div>
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Mobile Vector *</label>
                    <div className="relative">
                      <Phone size={16} className="absolute left-3 top-3.5 text-gray-400" />
                      <input
                        required
                        type="tel"
                        name="mobile"
                        value={form.mobile}
                        onChange={handleChange}
                        placeholder="+1 (555) 000-0000"
                        className="w-full pl-9 pr-3 p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                      />
                    </div>
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Target Account Assignment Role *</label>
                    <input
                      required
                      type="text"
                      name="clientRole"
                      value={form.clientRole}
                      onChange={handleChange}
                      placeholder="e.g. Diagnostic Centre, Hospital"
                      className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                    />
                  </div>
                </div>
              </div>

              {/* Grid Set 2: Geographic & Franchise Layout */}
              <div className="border-t border-gray-100 pt-5">
                <h3 className="text-xs font-bold uppercase tracking-wider text-red-600 mb-3 flex items-center gap-1.5">
                  <Globe size={14} /> Regional & Network Attributes
                </h3>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  <div className="md:col-span-1">
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Franchise Node Flag</label>
                    <select
                      name="isFranchise"
                      value={form.isFranchise}
                      onChange={handleChange}
                      className="w-full p-2.5 bg-white border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                    >
                      <option value="false">Standard Account</option>
                      <option value="true">Active Franchise Entity</option>
                    </select>
                  </div>
                  <div className="md:col-span-1">
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Country Location</label>
                    <input
                      type="text"
                      name="country"
                      value={form.country}
                      onChange={handleChange}
                      placeholder="United States"
                      className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                    />
                  </div>
                  <div className="md:col-span-1">
                    <label className="block text-xs font-semibold text-gray-600 mb-1">State / Province</label>
                    <input
                      type="text"
                      name="state"
                      value={form.state}
                      onChange={handleChange}
                      placeholder="California"
                      className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                    />
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-gray-600 mb-1">City Jurisdiction</label>
                    <input
                      type="text"
                      name="city"
                      value={form.city}
                      onChange={handleChange}
                      placeholder="San Francisco"
                      className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                    />
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Postal / Zip Code</label>
                    <input
                      type="text"
                      name="postalCode"
                      value={form.postalCode}
                      onChange={handleChange}
                      placeholder="94105"
                      className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                    />
                  </div>
                  <div className="md:col-span-3">
                    <label className="block text-xs font-semibold text-gray-600 mb-1">Physical Street Address Vector</label>
                    <div className="relative">
                      <MapPin size={16} className="absolute left-3 top-3.5 text-gray-400" />
                      <input
                        type="text"
                        name="address"
                        value={form.address}
                        onChange={handleChange}
                        placeholder="123 Innovation Boulevard, Suite 400"
                        className="w-full pl-9 pr-3 p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                      />
                    </div>
                  </div>
                </div>
              </div>

              {/* Grid Set 3: Structural Security Context (Omit during Edit Execution) */}
              {!editMode && (
                <div className="border-t border-gray-100 pt-5">
                  <h3 className="text-xs font-bold uppercase tracking-wider text-red-600 mb-3 flex items-center gap-1.5">
                    <ShieldCheck size={14} /> Account Credentials & Cryptography Tokens
                  </h3>
                  <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <div>
                      <label className="block text-xs font-semibold text-gray-600 mb-1">Plaintext Password *</label>
                      <input
                        required={!editMode}
                        type="password"
                        name="password"
                        value={form.password}
                        onChange={handleChange}
                        placeholder="••••••••"
                        className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                      />
                    </div>
                    <div>
                      <label className="block text-xs font-semibold text-gray-600 mb-1">Secure Password Hash String</label>
                      <input
                        type="text"
                        name="passwordHash"
                        value={form.passwordHash}
                        onChange={handleChange}
                        placeholder="SHA-512 Matrix Vector"
                        className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                      />
                    </div>
                    <div>
                      <label className="block text-xs font-semibold text-gray-600 mb-1">Cryptographic Security Salt</label>
                      <input
                        type="text"
                        name="passwordSalt"
                        value={form.passwordSalt}
                        onChange={handleChange}
                        placeholder="Salt Encryption Hash"
                        className="w-full p-2.5 border border-gray-300 rounded-lg text-sm outline-none focus:ring-2 focus:ring-red-500/20 focus:border-red-600 transition"
                      />
                    </div>
                  </div>
                </div>
              )}

              {/* Action Buttons Container */}
              <div className="border-t border-gray-100 pt-4 flex items-center justify-end gap-3 sticky bottom-0 bg-white pb-2">
                <button
                  type="button"
                  onClick={() => setIsModalOpen(false)}
                  className="px-4 py-2 border border-gray-300 rounded-lg text-sm font-medium text-gray-700 bg-white hover:bg-gray-50 transition"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={saving}
                  className="px-4 py-2 bg-red-600 text-white rounded-lg text-sm font-medium hover:bg-red-700 transition disabled:opacity-60 disabled:cursor-not-allowed min-w-[80px] flex items-center justify-center"
                >
                  {saving ? (
                    <span className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                  ) : editMode ? (
                    "Update"
                  ) : (
                    "Create"
                  )}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default ManageClients;