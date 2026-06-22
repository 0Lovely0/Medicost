import {
  HeartHandshake,
  ShieldCheck,
  Hospital,
  BadgeIndianRupee,
  Search,
  CheckCircle2,
  ArrowRight,
  CalendarDays,
  Users,
  Stethoscope,
  Building2,
  Phone,
  Star,
} from "lucide-react";

export default function FreeTreatmentPage() {
  const services = [
    {
      title: "Ayushman Bharat",
      icon: ShieldCheck,
      desc: "Find hospitals and treatments covered under PM-JAY.",
    },
    {
      title: "Free Surgeries",
      icon: Stethoscope,
      desc: "Access charitable and government-sponsored surgeries.",
    },
    {
      title: "Health Camps",
      icon: CalendarDays,
      desc: "Discover free health checkups and screening camps.",
    },
    {
      title: "Charity Hospitals",
      icon: Hospital,
      desc: "Hospitals offering free or subsidized treatments.",
    },
    {
      title: "Financial Assistance",
      icon: BadgeIndianRupee,
      desc: "Support programs for patients facing financial hardship.",
    },
    {
      title: "NGO Support",
      icon: HeartHandshake,
      desc: "Connect with NGOs helping patients access treatment.",
    },
  ];

  const schemes = [
    {
      name: "Ayushman Bharat PM-JAY",
      coverage: "₹5 Lakh Coverage",
      beneficiaries: "Low Income Families",
    },
    {
      name: "State Health Schemes",
      coverage: "Varies by State",
      beneficiaries: "Eligible Residents",
    },
    {
      name: "Cancer Assistance Programs",
      coverage: "Treatment Support",
      beneficiaries: "Cancer Patients",
    },
    {
      name: "NGO Medical Aid",
      coverage: "Financial Assistance",
      beneficiaries: "Needy Patients",
    },
  ];

  const stats = [
    { value: "10,000+", label: "Patients Assisted" },
    { value: "500+", label: "Partner Hospitals" },
    { value: "100+", label: "Government Schemes" },
    { value: "24x7", label: "Support Team" },
  ];

  return (
    <div className="bg-white">
      {/* HERO */}
     {/* HERO */}
<section
  className="relative h-[300px] md:h-[450px] flex items-center justify-center bg-cover bg-center"
  style={{
    backgroundImage: "url('/background.jpeg')",
  }}
>
  {/* Overlay */}
  <div className="absolute inset-0 bg-slate-900/70" />

  {/* Content */}
  <div className="relative z-10 text-center px-6">
    {/* Breadcrumb */}
    <div className="flex items-center justify-center gap-3 text-white text-lg md:text-xl">
      <HeartHandshake size={20} />
      <span>/</span>
      <span>Free Treatment & Health Services</span>
    </div>

    {/* Heading */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Free Treatment &
      <span className="block text-[var(--color-brand-cream)]">
        Health Services
      </span>
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Discover government schemes, free treatment programs,
      health camps, charitable hospitals, and financial
      assistance opportunities available across India.
    </p>
  </div>
</section>

      {/* SEARCH */}
      <section className="-mt-12 relative z-10">
        <div className="max-w-6xl mx-auto px-6">
          <div className="bg-white rounded-3xl shadow-2xl border border-slate-200 p-8">
            <div className="grid lg:grid-cols-4 gap-4">
              <input
                placeholder="Search Treatment"
                className="border rounded-xl px-4 py-3"
              />

              <input
                placeholder="State / City"
                className="border rounded-xl px-4 py-3"
              />

              <select className="border rounded-xl px-4 py-3">
                <option>Select Program</option>
                <option>Ayushman Bharat</option>
                <option>Free Surgery</option>
                <option>Health Camps</option>
                <option>NGO Assistance</option>
              </select>

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl flex items-center justify-center gap-2 font-semibold">
                <Search size={18} />
                Find Support
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* STATS */}
      <section className="w-full mx-auto px-6 py-20">
        <div className="grid md:grid-cols-2 lg:grid-cols-4 gap-6">
          {stats.map((item) => (
            <div
              key={item.label}
              className="rounded-3xl border border-slate-200 p-8 text-center"
            >
              <h3 className="text-4xl font-bold text-[var(--color-brand-red)]">
                {item.value}
              </h3>
              <p className="mt-2 text-slate-600 text-xl">{item.label}</p>
            </div>
          ))}
        </div>
      </section>

      {/* SERVICES */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <span className="font-semibold text-[var(--color-brand-red)]">
              SUPPORT PROGRAMS
            </span>

            <h2 className="text-4xl md:text-5xl font-bold mt-4">
              Healthcare Assistance Services
            </h2>
          </div>

          <div className="grid md:grid-cols-2 xl:grid-cols-3 gap-8 mt-16">
            {services.map((service) => {
              const Icon = service.icon;

              return (
                <div
                  key={service.title}
                  className="bg-white rounded-3xl border border-slate-200 p-8 hover:shadow-xl transition-all"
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

                  <p className="mt-4 text-slate-600 text-xl">
                    {service.desc}
                  </p>

                  <button className="mt-6 flex items-center gap-2 text-[var(--color-brand-red)] font-semibold">
                    Learn More
                    <ArrowRight size={16} />
                  </button>
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {/* SCHEMES */}
      <section className="py-24">
        <div className="max-w-7xl mx-auto px-6">
          <div className="flex items-center justify-between flex-wrap gap-4">
            <div>
              <span className="font-semibold text-[var(--color-brand-red)]">
                GOVERNMENT & NGO PROGRAMS
              </span>

              <h2 className="text-4xl md:text-5xl font-bold mt-3">
                Popular Assistance Schemes
              </h2>
            </div>
          </div>

          <div className="overflow-x-auto mt-12">
            <table className="w-full bg-white rounded-3xl overflow-hidden shadow-lg">
              <thead className="bg-[var(--color-brand-navy)] text-white">
                <tr>
                  <th className="p-5 text-left">Scheme</th>
                  <th className="p-5 text-left">Coverage</th>
                  <th className="p-5 text-left">Beneficiaries</th>
                </tr>
              </thead>

              <tbody>
                {schemes.map((scheme, index) => (
                  <tr
                    key={scheme.name}
                    className={
                      index % 2 === 0 ? "bg-slate-50" : "bg-white"
                    }
                  >
                    <td className="p-5 font-semibold">
                      {scheme.name}
                    </td>
                    <td className="p-5">{scheme.coverage}</td>
                    <td className="p-5">{scheme.beneficiaries}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </section>

      {/* BENEFITS */}
      <section className="bg-[var(--color-brand-cream)] py-14">
        <div className="w-full mx-auto px-10">
          <div className="grid lg:grid-cols-2 gap-14 items-center">
            <div>
              <h2 className="text-5xl font-bold text-[var(--color-brand-navy)]">
                How Medicost Helps
              </h2>

              <div className="space-y-5 mt-10">
                {[
                  "Verify Eligibility for Health Schemes",
                  "Find Free Treatment Hospitals",
                  "Connect with NGOs & Charities",
                  "Locate Nearby Health Camps",
                  "Treatment Cost Guidance",
                  "Dedicated Patient Support Team",
                ].map((item) => (
                  <div
                    key={item}
                    className="flex items-center gap-3"
                  >
                    <CheckCircle2
                      size={20}
                      className="text-green-600"
                    />
                    <span>{item}</span>
                  </div>
                ))}
              </div>
            </div>

            <div className="rounded-[32px] bg-white p-10 shadow-xl">
              <div className="space-y-8">
                <div className="flex gap-4">
                  <Hospital
                    className="text-[var(--color-brand-red)]"
                    size={30}
                  />
                  <div>
                    <h3 className="font-bold text-xl">
                      Partner Hospitals
                    </h3>
                    <p className="text-slate-600">
                      Access a network of verified hospitals.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <Users
                    className="text-[var(--color-brand-red)]"
                    size={30}
                  />
                  <div>
                    <h3 className="font-bold text-xl">
                      Patient Guidance
                    </h3>
                    <p className="text-slate-600">
                      Expert support through every step.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <Building2
                    className="text-[var(--color-brand-red)]"
                    size={30}
                  />
                  <div>
                    <h3 className="font-bold text-xl">
                      Government Programs
                    </h3>
                    <p className="text-slate-600">
                      Explore healthcare support opportunities.
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="py-14">
        <div className="max-w-4xl mx-auto text-center px-6">
          <HeartHandshake
            size={60}
            className="mx-auto "
          />

          <h2 className="mt-6 text-5xl font-bold ">
            Need Help Finding Free Treatment?
          </h2>

          <p className="mt-5 text-xl">
            Our team can help you explore government schemes,
            charitable programs, and affordable treatment options.
          </p>

          <div className="flex flex-wrap justify-center gap-4 mt-10">
            <button className="px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold flex items-center gap-2">
              Check Eligibility
              <ArrowRight size={18} />
            </button>

            <button className="px-8 py-4 rounded-xl bg-white text-[var(--color-brand-navy)] font-semibold flex items-center gap-2">
              <Phone size={18} />
              Talk To Advisor
            </button>
          </div>
        </div>
      </section>
    </div>
  );
}