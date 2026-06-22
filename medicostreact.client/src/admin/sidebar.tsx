import { useState } from "react";
import { NavLink } from "react-router-dom";
import { useNavigate } from "react-router-dom";
import { useLocation } from "react-router-dom";
import {
  LayoutDashboard,
  ShieldCheck,
  Users,
  UserCheck,
  BriefcaseMedical,
  BarChart3,
  LogOut,
  ChevronDown,
  Bell,
  Settings,
} from "lucide-react";

type SidebarItem = {
  title: string;
  icon: React.ElementType;
  path?: string;
  children?: {
    title: string;
    path: string;
  }[];
};

const sidebarItems: SidebarItem[] = [
  {
    title: "Dashboard",
    icon: LayoutDashboard,
    path: "/admin/dashboard",
  },

  {
    title: "User Management",
    icon: Users,
    children: [
      {
        title: "Roles",
        path: "/admin/roles",
      },
      {
        title: "Clients",
        path: "/admin/clients",
      },
      {
        title: "Hospitals",
        path: "/admin/hospitals",
      },
    ],
  },

  {
    title: "Medical Catalog",
    icon: BriefcaseMedical,
    children: [
      {
        title: "Service Categories",
        path: "/admin/service-categories",
      },
      {
        title: "Services",
        path: "/admin/services",
      },
      {
        title: "Procedures",
        path: "/admin/procedures",
      },
      {
        title: "Procedure Inclusions",
        path: "/admin/procedure-inclusions",
      },
      {
        title: "Procedure Exclusions",
        path: "/admin/procedure-exclusions",
      },
      {
        title: "Procedure FAQs",
        path: "/admin/procedure-faqs",
      },
    ],
  },

  {
    title: "CRM",
    icon: UserCheck,
    children: [
      {
        title: "Inquiries",
        path: "/admin/inquiries",
      },
      {
        title: "Leads",
        path: "/admin/leads",
      },
      {
        title: "Lead Notes",
        path: "/admin/lead-notes",
      },
      {
        title: "Medical Documents",
        path: "/admin/medical-documents",
      },
    ],
  },

  {
    title: "Hospital Management",
    icon: ShieldCheck,
    children: [
      {
        title: "Hospital Assignments",
        path: "/admin/hospital-assignments",
      },
      {
        title: "Hospital Procedures",
        path: "/admin/hospital-procedures",
      },
      {
        title: "Package Moderation",
        path: "/admin/package-moderation",
      },
    ],
  },

  {
    title: "Estimates & Packages",
    icon: BarChart3,
    children: [
      {
        title: "Estimates",
        path: "/admin/estimates",
      },
      {
        title: "Packages",
        path: "/admin/packages",
      },
      {
        title: "Commissions",
        path: "/admin/commissions",
      },
    ],
  },

  {
    title: "Notifications",
    icon: Bell,
    path: "/admin/notifications",
  },

  {
    title: "Settings",
    icon: Settings,
    path: "/admin/settings",
  },
];

const Sidebar = () => {
  const navigate = useNavigate();
  const location = useLocation();

  const [openMenus, setOpenMenus] = useState<string[]>(() =>
    sidebarItems
      .filter((item) =>
        item.children?.some((child) =>
          location.pathname.startsWith(child.path),
        ),
      )
      .map((item) => item.title),
  );

  const handleLogout = () => {
    localStorage.clear();
    navigate("/");
  };
  const toggleMenu = (title: string) => {
    setOpenMenus((prev) =>
      prev.includes(title)
        ? prev.filter((item) => item !== title)
        : [...prev, title],
    );
  };

  const user = JSON.parse(localStorage.getItem("user") || "{}");

  const linkClass = ({ isActive }: { isActive: boolean }) =>
    `flex items-center gap-3 px-6 py-3 transition-colors duration-200 ${
      isActive
        ? "bg-white/10 text-white font-medium"
        : "text-white/60 hover:text-white hover:bg-white/5"
    }`;

  return (
    <aside className="fixed left-0 top-0 w-72 h-screen bg-[var(--color-brand-navy)] text-white flex flex-col shadow-2xl">
      {/* Logo Section */}
      <div className="h-20 flex items-center gap-3 px-6 border-b border-white/5">
        <div className="w-10 h-10 rounded-lg bg-white/10 flex items-center justify-center overflow-hidden">
          <img src="/logo.jpeg" alt="Logo" className="w-6 h-6 object-contain" />
        </div>
        <div>
          <h1 className="font-bold text-xl tracking-tight">MediCost</h1>
          <p className="text-xs uppercase tracking-widest text-white/50">
            Admin Panel
          </p>
        </div>
      </div>

      {/* Navigation */}
      <nav className="flex-1 overflow-y-auto py-4 hide-scrollbar">
        {sidebarItems.map((item) => {
          const Icon = item.icon;

          if (item.children) {
            const isOpen = openMenus.includes(item.title);
            return (
              <div key={item.title}>
                <button
                  onClick={() => toggleMenu(item.title)}
                  className={`w-full flex items-center justify-between px-6 py-3 transition-colors ${
                    isOpen ? "text-white" : "text-white/60 hover:text-white"
                  }`}
                >
                  <div className="flex items-center gap-3">
                    <Icon size={20} />
                    <span className="font-medium">{item.title}</span>
                  </div>
                  <ChevronDown
                    size={18}
                    className={`transition-transform ${isOpen ? "rotate-180" : ""}`}
                  />
                </button>
                {isOpen && (
                  <div className="bg-black/10 py-1">
                    {item.children.map((child) => (
                      <NavLink
                        key={child.path}
                        to={child.path}
                        className={({ isActive }) =>
                          `block py-2 pl-14 text-sm transition ${
                            isActive
                              ? "text-[var(--color-brand-cream)]"
                              : "text-white/50 hover:text-white"
                          }`
                        }
                      >
                        {child.title}
                      </NavLink>
                    ))}
                  </div>
                )}
              </div>
            );
          }

          return (
            <NavLink key={item.title} to={item.path!} className={linkClass}>
              <Icon size={20} />
              <span>{item.title}</span>
            </NavLink>
          );
        })}
      </nav>

      {/* Logout */}
      <div className="p-6 border-t border-white/5">
        <div className="mb-4">
          <p className="font-medium text-white">{user?.username || "Admin"}</p>

          <p className="text-xs text-white/50">
            {user?.type || "Administrator"}
          </p>
        </div>

        <button
          onClick={handleLogout}
          className="flex items-center gap-3 text-white/60 hover:text-red-400 transition-colors"
        >
          <LogOut size={20} />
          <span className="font-medium">Logout</span>
        </button>
      </div>
    </aside>
  );
};

export default Sidebar;
