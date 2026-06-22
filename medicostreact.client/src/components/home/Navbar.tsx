import { useState } from "react";
import { Menu, X, Home } from "lucide-react";
import { NavLink } from "react-router-dom";

const Navbar = () => {
  const [isOpen, setIsOpen] = useState(false);

  const row1Links = [
    { name: "About Us", path: "/about" },
    { name: "How It Works", path: "/how-it-works" },
    { name: "Hospitals", path: "/hospitals" },
    { name: "Diagnostic Center", path: "/diagnostic-center" },
    { name: "Clinical Lab", path: "/clinical-lab" },
    { name: "Doctors", path: "/doctors" },
    { name: "Treatment Cost Packages", path: "/packages" },
  ];

  const row2Links = [
    { name: "Ambulance", path: "/ambulance" },
    { name: "Health Care At Home", path: "/health-care-at-home" },
    { name: "Health Insurance", path: "/health-insurance" },
    { name: "Free Treatment/Health Services", path: "/free-service" },
    { name: "Doctor e-Consult", path: "/doctor-consult" },
  ];

  const getLinkClass = ({ isActive }: { isActive: boolean }) =>
    `relative transition-all duration-300 hover:text-brand-cream
    ${
      isActive
        ? "text-brand-cream underline underline-offset-8 decoration-2 decoration-brand-red"
        : "text-white"
    }`;

  return (
    <nav className="bg-brand-navy shadow-lg sticky top-0 z-50 border-b border-[#002538]">
      <div className="max-w-7xl mx-auto px-10 py-10">
        <div className="flex justify-between items-center h-24">
          {/* Logo */}
          <div
            className="flex items-center cursor-pointer shrink-0 gap-2"
            onClick={() => (window.location.href = "/")}
          >
            <img
              src="/medi.png"
              alt="Medicost Logo"
              className="h-16 w-auto"
            />
             <img
              src="/logo.jpeg"
              alt="Medicost Logo"
              className="h-16 w-auto"
            />
          </div>

          {/* Desktop Navigation */}
          <div className="hidden lg:flex flex-col gap-3 text-sm font-semibold">
            {/* First Row */}
            <div className="flex items-center justify-end gap-6">
              <NavLink to="/" className={getLinkClass} end>
                <Home size={18} />
              </NavLink>

              {row1Links.map((link) => (
                <NavLink
                  key={link.name}
                  to={link.path}
                  className={getLinkClass}
                >
                  {link.name}
                </NavLink>
              ))}
            </div>

            {/* Second Row */}
            <div className="flex items-center justify-end gap-6">
              {row2Links.map((link) => (
                <NavLink
                  key={link.name}
                  to={link.path}
                  className={getLinkClass}
                >
                  {link.name}
                </NavLink>
              ))}
            </div>
          </div>

          {/* Mobile Menu Button */}
          <button
            className="lg:hidden p-2 text-white"
            onClick={() => setIsOpen(!isOpen)}
          >
            {isOpen ? <X size={28} /> : <Menu size={28} />}
          </button>
        </div>

        {/* Mobile Navigation */}
        {isOpen && (
          <div className="lg:hidden mt-4 pb-6">
            <div className="flex flex-col gap-4 text-white font-medium">
              <NavLink
                to="/"
                end
                className={getLinkClass}
                onClick={() => setIsOpen(false)}
              >
                <Home size={20} />
              </NavLink>

              {row1Links.map((link) => (
                <NavLink
                  key={link.name}
                  to={link.path}
                  className={getLinkClass}
                  onClick={() => setIsOpen(false)}
                >
                  {link.name}
                </NavLink>
              ))}

              <div className="border-t border-white/20 my-2" />

              {row2Links.map((link) => (
                <NavLink
                  key={link.name}
                  to={link.path}
                  className={getLinkClass}
                  onClick={() => setIsOpen(false)}
                >
                  {link.name}
                </NavLink>
              ))}
            </div>
          </div>
        )}
      </div>
    </nav>
  );
};

export default Navbar;