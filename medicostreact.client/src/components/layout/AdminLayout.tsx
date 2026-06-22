import { Outlet } from "react-router-dom";
import Sidebar from "../../admin/sidebar";

const AdminLayout = () => {
  return (
    <div className="bg-slate-50">
      <Sidebar />

      <main className="ml-72 min-h-screen p-6">
        <Outlet />
      </main>
    </div>
  );
};

export default AdminLayout;