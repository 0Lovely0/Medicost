import {
  FlaskConical,
  TestTube,
  Microscope,
  Home,
  ShieldCheck,
  Clock3,
  Search,
  MapPin,
  ArrowRight,
  CheckCircle2,
} from "lucide-react";

export default function ClinicalLabPage() {
  const services = [
    {
      title: "Blood Tests",
      icon: TestTube,
      desc: "CBC, Sugar, Lipid Profile and more.",
    },
    {
      title: "Urine Analysis",
      icon: FlaskConical,
      desc: "Routine and advanced urine diagnostics.",
    },
    {
      title: "Pathology Tests",
      icon: Microscope,
      desc: "Accurate pathology and disease detection.",
    },
    {
      title: "Home Collection",
      icon: Home,
      desc: "Sample collection from your doorstep.",
    },
  ];

  const labs = [
    {
      name: "Dr Lal PathLabs",
      city: "Delhi",
    },
    {
      name: "Thyrocare",
      city: "Mumbai",
    },
    {
      name: "Metropolis Healthcare",
      city: "Chandigarh",
    },
  ];

  const packages = [
    "Basic Blood Screening",
    "Diabetes Profile",
    "Women's Wellness Package",
    "Full Body Checkup",
  ];

  return (
    <div className="bg-white">
      {/* HERO */}
    {/* HERO */}
<section
  className="relative h-[300px] md:h-[450px] flex items-center justify-center bg-cover bg-center"
  style={{
    backgroundImage:
      "url('/background.jpeg')",
  }}
>
  {/* Overlay */}
  <div className="absolute inset-0 bg-slate-900/70" />

  {/* Content */}
  <div className="relative z-10 text-center px-6">
    {/* Breadcrumb */}
    <div className="flex items-center justify-center gap-3 text-white text-lg md:text-xl">
      <Home size={20} />
      <span>/</span>
      <span>Clinical Laboratory Services</span>
    </div>

    {/* Heading */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Clinical Laboratory Services
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Compare trusted pathology laboratories, book tests, access health
      packages, and get reports from reliable diagnostic partners.
    </p>
  </div>
</section>
      {/* SEARCH */}
      <section className="-mt-10 relative z-10">
        <div className="max-w-5xl mx-auto px-6">
          <div className="bg-white rounded-3xl shadow-xl border border-slate-200 p-6">
            <div className="grid md:grid-cols-3 gap-4">
              <div className="relative">
                <Search
                  size={18}
                  className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-400"
                />

                <input
                  placeholder="Search lab test..."
                  className="w-full pl-11 pr-4 py-3 border rounded-xl outline-none"
                />
              </div>

              <select className="px-4 py-3 border rounded-xl">
                <option>Select City</option>
                <option>Delhi</option>
                <option>Mumbai</option>
                <option>Chandigarh</option>
              </select>

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl font-semibold">
                Search
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* SERVICES */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          <h2 className="text-5xl font-bold">
            Clinical Lab Services
          </h2>

          <p className="mt-4 text-slate-600 text-xl">
            Comprehensive pathology and laboratory testing solutions.
          </p>
        </div>

        <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
          {services.map((service) => {
            const Icon = service.icon;

            return (
              <div
                key={service.title}
                className="rounded-3xl border border-slate-200 p-8 hover:shadow-xl transition-all"
              >
                <div className="w-16 h-16 rounded-2xl bg-[var(--color-brand-cream)] flex items-center justify-center">
                  <Icon
                    size={30}
                    className="text-[var(--color-brand-navy)]"
                  />
                </div>

                <h3 className="mt-6 text-2xl font-bold">
                  {service.title}
                </h3>

                <p className="mt-3 text-slate-600 text-xl">
                  {service.desc}
                </p>
              </div>
            );
          })}
        </div>
      </section>

      {/* FEATURED LABS */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-center text-5xl font-bold">
            Featured Clinical Labs
          </h2>

          <div className="grid md:grid-cols-2 xl:grid-cols-3 gap-8 mt-16">
            {labs.map((lab) => (
              <div
                key={lab.name}
                className="bg-white rounded-3xl overflow-hidden border border-slate-200 hover:shadow-xl transition-all text-xl"
              >
                <div className="h-52 bg-[var(--color-brand-navy)] flex items-center justify-center">
                  <Microscope
                    size={60}
                    className="text-[var(--color-brand-cream)]"
                  />
                </div>

                <div className="p-8">
                  <h3 className="text-2xl font-bold">
                    {lab.name}
                  </h3>

                  <div className="flex items-center gap-2 mt-3 text-slate-500">
                    <MapPin size={18} />
                    {lab.city}
                  </div>

                  <div className="flex items-center gap-2 mt-5 text-green-600">
                    <ShieldCheck size={18} />
                    NABL Accredited
                  </div>

                  <button className="mt-6 flex items-center gap-2 text-[var(--color-brand-red)] font-semibold">
                    View Details
                    <ArrowRight size={18} />
                  </button>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* PACKAGES */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          <h2 className="text-5xl font-bold">
            Popular Health Packages
          </h2>
        </div>

        <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
          {packages.map((item) => (
            <div
              key={item}
              className="border border-slate-200 rounded-3xl p-8 hover:shadow-xl transition-all"
            >
              <h3 className="font-bold text-2xl">
                {item}
              </h3>

              <ul className="space-y-3 mt-6">
                <li className="flex items-center gap-2">
                  <CheckCircle2 size={18} />
                  Multiple Parameters
                </li>

                <li className="flex items-center gap-2">
                  <CheckCircle2 size={18} />
                  Digital Reports
                </li>

                <li className="flex items-center gap-2">
                  <CheckCircle2 size={18} />
                  Expert Analysis
                </li>
              </ul>

              <button className="w-full mt-8 bg-[var(--color-brand-navy)] text-white py-3 rounded-xl">
                View Package
              </button>
            </div>
          ))}
        </div>
      </section>

      {/* WHY CHOOSE */}
      <section className="bg-[var(--color-brand-cream)] py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-center text-5xl font-bold text-[var(--color-brand-navy)]">
            Why Choose Medicost Labs?
          </h2>

          <div className="grid md:grid-cols-3 gap-8 mt-16">
            <div className="bg-white p-8 rounded-3xl">
              <Clock3 className="text-[var(--color-brand-red)]" />
              <h3 className="font-bold text-2xl mt-4">
                Fast Reports
              </h3>
              <p className="mt-3 text-slate-600 text-xl">
                Receive reports quickly and securely online.
              </p>
            </div>

            <div className="bg-white p-8 rounded-3xl">
              <ShieldCheck className="text-[var(--color-brand-red)]" />
              <h3 className="font-bold text-xl mt-4">
                Trusted Labs
              </h3>
              <p className="mt-3 text-slate-600 text-xl">
                Verified and accredited laboratory partners.
              </p>
            </div>

            <div className="bg-white p-8 rounded-3xl">
              <Home className="text-[var(--color-brand-red)]" />
              <h3 className="font-bold text-xl mt-4">
                Home Collection
              </h3>
             <p className="mt-3 text-slate-600 text-xl">
                Convenient doorstep sample collection services.
              </p>
            </div>
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="bg-white py-20">
        <div className="max-w-4xl mx-auto text-center px-6">
          <h2 className="text-5xl font-bold">
            Find the Right Clinical Lab Today
          </h2>

          <p className="mt-5 text-xl">
            Compare labs, check packages, and book tests from
            trusted healthcare providers.
          </p>

          <button className="mt-8 px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold">
            Explore Labs
          </button>
        </div>
      </section>
    </div>
  );
}