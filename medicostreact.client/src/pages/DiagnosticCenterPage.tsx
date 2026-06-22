import {
  Search,
  Microscope,
  Scan,
  Activity,
  HeartPulse,
  MapPin,
  ArrowRight,
  Home
} from "lucide-react";

export default function DiagnosticCenterPage() {
  const tests = [
    {
      title: "Blood Test",
      icon: Activity,
    },
    {
      title: "MRI Scan",
      icon: Scan,
    },
    {
      title: "CT Scan",
      icon: Scan,
    },
    {
      title: "Ultrasound",
      icon: HeartPulse,
    },
  ];

  const centers = [
    {
      name: "Dr Lal PathLabs",
      city: "Delhi",
    },
    {
      name: "Thyrocare",
      city: "Mumbai",
    },
    {
      name: "Metropolis",
      city: "Chandigarh",
    },
  ];

  return (
    <div className="bg-white">
      {/* Hero */}
     {/* Hero */}
<section
  className="relative h-[300px] md:h-[450px] flex items-center justify-center bg-cover bg-center"
  style={{
    backgroundImage:
      "url('/background.jpeg')", // replace with your image
  }}
>
  {/* Dark Overlay */}
  <div className="absolute inset-0 bg-slate-900/70" />

  {/* Content */}
  <div className="relative z-10 text-center px-6">
    {/* Breadcrumb */}
    <div className="flex items-center justify-center gap-3 text-white text-lg md:text-xl">
      <Home size={20} />
      <span>/</span>
      <span>Diagnostic Centers</span>
    </div>

    {/* Title */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Diagnostic Centers
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Find trusted diagnostic centers, compare tests, and access healthcare
      diagnostics with confidence.
    </p>
  </div>
</section>

      {/* Search */}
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
                  placeholder="Search test or center..."
                  className="w-full pl-11 pr-4 py-3 border rounded-xl outline-none"
                />
              </div>

              <select className="px-4 py-3 border rounded-xl">
                <option>All Cities</option>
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

      {/* Popular Tests */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          <h2 className="text-5xl font-bold text-slate-900">
            Popular Diagnostic Tests
          </h2>

          <p className="mt-4 text-slate-600 text-xl">
            Frequently searched healthcare diagnostics.
          </p>
        </div>

        <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
          {tests.map((test) => {
            const Icon = test.icon;

            return (
              <div
                key={test.title}
                className="bg-white border border-slate-200 rounded-3xl p-8 hover:shadow-xl transition-all"
              >
                <div className="w-16 h-16 rounded-2xl bg-[var(--color-brand-cream)] flex items-center justify-center">
                  <Icon
                    size={30}
                    className="text-[var(--color-brand-navy)]"
                  />
                </div>

                <h3 className="mt-6 text-xl font-bold">
                  {test.title}
                </h3>
              </div>
            );
          })}
        </div>
      </section>

      {/* Centers */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-5xl font-bold text-center">
            Featured Diagnostic Centers
          </h2>

          <div className="grid md:grid-cols-2 xl:grid-cols-3 gap-8 mt-16">
            {centers.map((center) => (
              <div
                key={center.name}
                className="bg-white rounded-3xl border border-slate-200 overflow-hidden hover:shadow-xl transition-all"
              >
                <div className="h-56 bg-[var(--color-brand-navy)] flex items-center justify-center">
                  <Microscope
                    size={60}
                    className="text-[var(--color-brand-cream)]"
                  />
                </div>

                <div className="p-8">
                  <h3 className="text-2xl font-bold">
                    {center.name}
                  </h3>

                  <div className="flex items-center gap-2 mt-3 text-slate-500">
                    <MapPin size={18} />
                    {center.city}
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

      {/* Packages */}
      <section className="w-full mx-auto px-6 py-24">
        <h2 className="text-5xl font-bold text-center">
          Health Checkup Packages
        </h2>

        <div className="grid md:grid-cols-3 gap-8 mt-16">
          {[
            "Basic Health Checkup",
            "Executive Health Checkup",
            "Full Body Checkup",
          ].map((pkg) => (
            <div
              key={pkg}
              className="rounded-3xl border border-slate-200 p-8 bg-white hover:shadow-xl transition-all"
            >
              <h3 className="text-2xl font-bold">
                {pkg}
              </h3>

              <p className="mt-4 text-slate-600 text-xl">
                Comprehensive diagnostic package designed for preventive
                healthcare monitoring.
              </p>

              <button className="mt-6 w-full bg-[var(--color-brand-navy)] text-white py-3 rounded-xl">
                View Package
              </button>
            </div>
          ))}
        </div>
      </section>

      {/* Why Choose */}
      <section className="py-24 bg-[var(--color-brand-cream)]">
        <div className="w-full mx-auto px-6">
          <h2 className="text-5xl font-bold text-center text-[var(--color-brand-navy)]">
            Why Choose Medicost Diagnostics?
          </h2>

          <div className="grid md:grid-cols-3 gap-8 mt-16">
            <div className="bg-white rounded-3xl p-8">
              <h3 className="font-bold text-xl">
                Trusted Centers
              </h3>

              <p className="mt-3 text-slate-600 text-xl">
                Access reliable and recognized diagnostic facilities.
              </p>
            </div>

            <div className="bg-white rounded-3xl p-8">
              <h3 className="font-bold text-xl">
                Easy Comparison
              </h3>

              <p className="mt-3 text-slate-600 text-xl">
                Compare services and diagnostic options effortlessly.
              </p>
            </div>

            <div className="bg-white rounded-3xl p-8">
              <h3 className="font-bold text-xl">
                Better Decisions
              </h3>

              <p className="mt-3 text-slate-600 text-xl">
                Make informed healthcare choices with confidence.
              </p>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}