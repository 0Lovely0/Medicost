import {
  Search,
  MapPin,
  Building2,
  BadgeCheck,
  ArrowRight,
  Home
} from "lucide-react";

export default function HospitalsPage() {
  const hospitals = [
    {
      id: 1,
      name: "Apollo Hospital",
      city: "New Delhi",
      accreditation: "NABH Accredited",
      image:
        "https://images.unsplash.com/photo-1519494026892-80bbd2d6fd0b",
    },
    {
      id: 2,
      name: "Fortis Hospital",
      city: "Mohali",
      accreditation: "NABH Accredited",
      image:
        "https://images.unsplash.com/photo-1576091160550-2173dba999ef",
    },
    {
      id: 3,
      name: "Medanta",
      city: "Gurugram",
      accreditation: "JCI Certified",
      image:
        "https://images.unsplash.com/photo-1538108149393-fbbd81895907",
    },
    {
      id: 4,
      name: "Max Healthcare",
      city: "Delhi",
      accreditation: "NABH Accredited",
      image:
        "https://images.unsplash.com/photo-1586773860418-d37222d8fce3",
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
      "url('/background.jpeg')", // replace with your hospital banner image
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
      <span>Hospitals</span>
    </div>

    {/* Heading */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Find The Right Hospital
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Explore trusted hospitals, compare healthcare providers, and discover
      quality medical services.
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
                  placeholder="Search hospitals..."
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
                Search Hospitals
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* Featured */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="flex justify-between items-center">
          <h2 className="text-5xl font-bold text-slate-900">
            Featured Hospitals
          </h2>

          <button className="text-[var(--color-brand-red)] font-semibold">
            View All
          </button>
        </div>

        <div className="grid lg:grid-cols-2 gap-8 mt-12">
          {hospitals.slice(0, 2).map((hospital) => (
            <div
              key={hospital.id}
              className="overflow-hidden rounded-3xl bg-white border border-slate-200 shadow-sm hover:shadow-xl transition-all"
            >
              <img
                src={hospital.image}
                alt={hospital.name}
                className="h-64 w-full object-cover"
              />

              <div className="p-8">
                <h3 className="text-2xl font-bold">
                  {hospital.name}
                </h3>

                <div className="flex items-center gap-2 mt-3 text-slate-500">
                  <MapPin size={18} />
                  {hospital.city}
                </div>

                <div className="flex items-center gap-2 mt-4 text-green-600">
                  <BadgeCheck size={18} />
                  {hospital.accreditation}
                </div>

                <button className="mt-6 flex items-center gap-2 text-[var(--color-brand-red)] font-semibold">
                  View Details
                  <ArrowRight size={18} />
                </button>
              </div>
            </div>
          ))}
        </div>
      </section>

      {/* Hospital Grid */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-5xl font-bold text-center">
            Browse Hospitals
          </h2>

          <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
            {hospitals.map((hospital) => (
              <div
                key={hospital.id}
                className="bg-white rounded-3xl border border-slate-200 overflow-hidden shadow-sm hover:shadow-xl transition-all"
              >
                <img
                  src={hospital.image}
                  alt={hospital.name}
                  className="h-52 w-full object-cover"
                />

                <div className="p-6">
                  <h3 className="font-bold text-lg">
                    {hospital.name}
                  </h3>

                  <p className="text-slate-500 mt-2">
                    {hospital.city}
                  </p>

                  <div className="mt-4 inline-flex items-center gap-2 rounded-full bg-[var(--color-brand-cream)] px-3 py-2 text-sm">
                    <BadgeCheck size={16} />
                    {hospital.accreditation}
                  </div>

                  <button className="mt-5 w-full bg-[var(--color-brand-navy)] text-white py-3 rounded-xl">
                    View Hospital
                  </button>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Why Choose */}
      <section className="py-24">
        <div className="w-full mx-auto px-6">
          <div className="rounded-[32px] bg-[var(--color-brand-cream)] p-12">
            <h2 className="text-5xl font-bold text-center text-[var(--color-brand-navy)]">
              Why Choose Our Listed Hospitals?
            </h2>

            <div className="grid md:grid-cols-3 gap-8 mt-12">
              <div className="bg-white rounded-2xl p-8">
                <Building2
                  className="text-[var(--color-brand-red)]"
                  size={32}
                />
                <h3 className="font-bold text-xl mt-4">
                  Trusted Institutions
                </h3>
              </div>

              <div className="bg-white rounded-2xl p-8">
                <BadgeCheck
                  className="text-[var(--color-brand-red)]"
                  size={32}
                />
                <h3 className="font-bold text-xl mt-4">
                  Accredited Facilities
                </h3>
              </div>

              <div className="bg-white rounded-2xl p-8">
                <Search
                  className="text-[var(--color-brand-red)]"
                  size={32}
                />
                <h3 className="font-bold text-xl mt-4">
                  Easy Comparison
                </h3>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}