const Footer = () => {
  return (
    <footer className="bg-brand-navy text-brand-light py-20 border-t border-[#002538]">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-12">
        
        {/* Brand Section */}
        <div className="space-y-4">
          <div className="flex items-center">
            <img src="/logo.jpeg" alt="Logo" className="h-15" />
            <span className="ml-2 font-bold text-5xl text-white tracking-tight">
              MediCost
            </span>
          </div>

          <p className="text-sm opacity-70 leading-relaxed max-w-xs">
            Making healthcare accessible worldwide through our global network
            of trusted medical facilities.
          </p>
        </div>

        {/* Quick Links */}
        <div>
          <h4 className="font-bold text-white mb-6 uppercase tracking-widest text-xs">
            Quick Links
          </h4>

          <ul className="space-y-3 text-sm opacity-80">
            {[
              "About Us",
              "How It Works",
              "Find Hospitals",
              "Compare Costs",
            ].map((link) => (
              <li key={link}>
                <a
                  href="#"
                  className="hover:text-red-500 transition-colors"
                >
                  {link}
                </a>
              </li>
            ))}
          </ul>
        </div>

        {/* Support */}
        <div>
          <h4 className="font-bold text-white mb-6 uppercase tracking-widest text-xs">
            Support
          </h4>

          <ul className="space-y-3 text-sm opacity-80">
            {[
              "FAQ",
              "Contact Us",
              "Privacy Policy",
              "Terms and Conditions",
            ].map((link) => (
              <li key={link}>
                <a
                  href="#"
                  className="hover:text-red-500 transition-colors"
                >
                  {link}
                </a>
              </li>
            ))}
          </ul>
        </div>

        {/* Contact Info */}
        <div className="space-y-4 text-sm opacity-80">
          <h4 className="font-bold text-white mb-6 uppercase tracking-widest text-xs">
            Contact Info
          </h4>

          <p>support@medicost.com</p>
          <p>+91 98828-55945</p>

          <p className="leading-relaxed">
            VPO-Mahadev, Teh. Sundernagar,
            <br />
            Distt. Mandi (H.P.)
          </p>
        </div>
      </div>

      {/* Bottom Bar */}
      <div className="max-w-7xl mx-auto px-4 mt-20 pt-8 border-t border-[#002538]">
        <div className="flex flex-col md:flex-row justify-between items-center gap-4 text-xs opacity-50 uppercase tracking-widest">
          <p>© 2026 MediCost. All rights reserved.</p>

          <p>Connecting patients with quality healthcare worldwide</p>
        </div>

        {/* Designed By Appilogics */}
        <div className="mt-6 text-center">
          <p className="text-xs md:text-sm text-white/70 tracking-[0.2em] uppercase">
            Designed & Developed By{" "}
            <span className="font-semibold text-brand-cream hover:text-red-500 transition-colors">
              Appilogics
            </span>
          </p>
        </div>
      </div>

      {/* Back To Top */}
      <div className="fixed bottom-8 right-8 z-50">
        <button
          onClick={() =>
            window.scrollTo({
              top: 0,
              behavior: "smooth",
            })
          }
          className="text-xs font-bold uppercase tracking-widest text-brand-light hover:text-red-500 transition-colors"
        >
          Back to Top ↑
        </button>
      </div>
    </footer>
  );
};

export default Footer;