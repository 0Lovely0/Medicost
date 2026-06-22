import {
  Shield,
  HeartPulse,
  Hospital,
  BadgeCheck,
  FileCheck,
  Wallet,
  Users,
  Stethoscope,
  ArrowRight,
  CheckCircle2,
  Phone,
  Search,
  Star,
} from "lucide-react";

export default function HealthInsurancePage() {
  const plans = [
    {
      title: "Individual Health Insurance",
      icon: HeartPulse,
      desc: "Comprehensive protection for your medical expenses.",
    },
    {
      title: "Family Floater Plans",
      icon: Users,
      desc: "Single policy covering your entire family.",
    },
    {
      title: "Senior Citizen Plans",
      icon: Shield,
      desc: "Specialized coverage designed for elderly care.",
    },
    {
      title: "Critical Illness Cover",
      icon: Stethoscope,
      desc: "Financial support for major medical conditions.",
    },
  ];

  const benefits = [
    "Cashless Hospitalization",
    "Pre & Post Hospitalization Coverage",
    "Day Care Procedures",
    "Emergency Ambulance Cover",
    "Annual Health Checkups",
    "Medicost Claim Assistance",
  ];

  const stats = [
    { value: "5000+", label: "Network Hospitals" },
    { value: "100+", label: "Insurance Plans" },
    { value: "98%", label: "Claim Assistance Support" },
    { value: "24x7", label: "Customer Helpdesk" },
  ];

  return (
    <div className="bg-white">
      {/* HERO */}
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
      <Shield size={20} />
      <span>/</span>
      <span>Health Insurance</span>
    </div>

    {/* Heading */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Health Insurance
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Compare health insurance plans, understand coverage,
      find cashless hospitals, and get expert claim support
      with Medicost.
    </p>
  </div>
</section>

      {/* SEARCH CARD */}
      <section className="-mt-12 relative z-10">
        <div className="max-w-6xl mx-auto px-6">
          <div className="bg-white rounded-3xl shadow-2xl border border-slate-200 p-8">
            <div className="grid lg:grid-cols-4 gap-4">
              <input
                placeholder="Age"
                className="border rounded-xl px-4 py-3"
              />

              <select className="border rounded-xl px-4 py-3">
                <option>Select Coverage</option>
                <option>Individual</option>
                <option>Family Floater</option>
                <option>Senior Citizen</option>
              </select>

              <input
                placeholder="City"
                className="border rounded-xl px-4 py-3"
              />

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl font-semibold flex items-center justify-center gap-2">
                <Search size={18} />
                Compare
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
              className="bg-white border border-slate-200 rounded-3xl p-8 text-center shadow-sm"
            >
              <h3 className="text-4xl font-bold text-[var(--color-brand-red)]">
                {item.value}
              </h3>
              <p className="mt-2 text-slate-600 text-xl">{item.label}</p>
            </div>
          ))}
        </div>
      </section>

      {/* PLAN TYPES */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <span className="text-[var(--color-brand-red)] font-semibold">
              INSURANCE OPTIONS
            </span>

            <h2 className="text-4xl md:text-5xl font-bold mt-4">
              Choose the Right Plan
            </h2>
          </div>

          <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
            {plans.map((plan) => {
              const Icon = plan.icon;

              return (
                <div
                  key={plan.title}
                  className="bg-white rounded-3xl p-8 border border-slate-200 hover:shadow-xl transition-all"
                >
                  <div className="w-16 h-16 rounded-2xl bg-[var(--color-brand-cream)] flex items-center justify-center">
                    <Icon
                      size={30}
                      className="text-[var(--color-brand-navy)]"
                    />
                  </div>

                  <h3 className="mt-6 text-2xl font-bold">
                    {plan.title}
                  </h3>

                  <p className="mt-4 text-slate-600 text-xl">
                    {plan.desc}
                  </p>

                  <button className="mt-6 text-[var(--color-brand-red)] font-semibold flex items-center gap-2 text-lg">
                    Learn More
                    <ArrowRight size={16} />
                  </button>
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {/* BENEFITS */}
      <section className="py-24">
        <div className="w-full mx-auto px-10">
          <div className="grid lg:grid-cols-2 gap-16 items-center">
            <div>
              <h2 className="text-5xl font-bold text-[var(--color-brand-navy)]">
                Coverage Benefits
              </h2>

              <p className="mt-6 text-slate-600 text-xl">
                Protect yourself and your family from unexpected
                healthcare expenses with extensive medical coverage.
              </p>

              <div className="mt-10 space-y-5">
                {benefits.map((item) => (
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

            <div className="bg-[var(--color-brand-cream)] rounded-[32px] p-10">
              <div className="space-y-8">
                <div className="flex gap-4">
                  <Hospital
                    size={28}
                    className="text-[var(--color-brand-red)]"
                  />
                  <div>
                    <h3 className="font-bold text-xl">
                      Cashless Hospitals
                    </h3>
                    <p className="text-slate-600">
                      Access treatment without upfront payments.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <FileCheck
                    size={28}
                    className="text-[var(--color-brand-red)]"
                  />
                  <div>
                    <h3 className="font-bold text-xl">
                      Claim Assistance
                    </h3>
                    <p className="text-slate-600">
                      End-to-end claim guidance from experts.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <Wallet
                    size={28}
                    className="text-[var(--color-brand-red)]"
                  />
                  <div>
                    <h3 className="font-bold text-xl">
                      Financial Protection
                    </h3>
                    <p className="text-slate-600">
                      Reduce the burden of medical costs.
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* HOW IT WORKS */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <h2 className="text-5xl font-bold">
              How It Works
            </h2>
          </div>

          <div className="grid md:grid-cols-4 gap-8 mt-16">
            {[
              "Tell Us Your Requirements",
              "Compare Insurance Plans",
              "Choose the Best Coverage",
              "Get Policy & Support",
            ].map((step, i) => (
              <div
                key={step}
                className="bg-white rounded-3xl p-8 border border-slate-200 text-center"
              >
                <div className="w-14 h-14 rounded-full bg-[var(--color-brand-red)] text-white flex items-center justify-center font-bold text-xl mx-auto">
                  {i + 1}
                </div>

                <h3 className="mt-6 text-xl">
                  {step}
                </h3>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* FEATURED INSURANCE PARTNERS */}
      <section className="py-24">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <span className="text-[var(--color-brand-red)] font-semibold">
              POPULAR PROVIDERS
            </span>

            <h2 className="text-5xl font-bold mt-4">
              Trusted Insurance Partners
            </h2>
          </div>

          <div className="grid md:grid-cols-2 lg:grid-cols-4 gap-8 mt-16">
            {[
              "Star Health",
              "HDFC ERGO",
              "ICICI Lombard",
              "Niva Bupa",
            ].map((company) => (
              <div
                key={company}
                className="bg-white border border-slate-200 rounded-3xl p-8 text-center hover:shadow-xl transition-all"
              >
                <BadgeCheck
                  size={42}
                  className="mx-auto text-[var(--color-brand-red)]"
                />

                <h3 className="mt-5 font-bold text-xl">
                  {company}
                </h3>

                <div className="flex justify-center gap-1 mt-3">
                  {[1, 2, 3, 4, 5].map((i) => (
                    <Star
                      key={i}
                      size={16}
                      fill="currentColor"
                    />
                  ))}
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="py-14">
        <div className="max-w-4xl mx-auto px-6 text-center">
          <Shield
            size={60}
            className="mx-auto "
          />

          <h2 className="mt-6 text-5xl font-bold">
            Protect Your Health & Finances
          </h2>

          <p className="mt-5 text-xl">
            Compare plans, find better coverage, and get expert
            assistance for every stage of your healthcare journey.
          </p>

          <div className="flex flex-wrap justify-center gap-4 mt-10">
            <button className="px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold inline-flex items-center gap-2">
              Compare Insurance Plans
              <ArrowRight size={18} />
            </button>

            <button className="px-8 py-4 rounded-xl bg-white text-[var(--color-brand-navy)] font-semibold inline-flex items-center gap-2">
              <Phone size={18} />
              Talk To Expert
            </button>
          </div>
        </div>
      </section>
    </div>
  );
}