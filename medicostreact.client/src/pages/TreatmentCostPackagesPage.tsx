import {
  Search,
  HeartPulse,
  Bone,
  Brain,
  Baby,
  ShieldCheck,
  IndianRupee,
  Building2,
  ArrowRight,
  CheckCircle2,
  BadgePercent,
  Home
} from "lucide-react";

export default function TreatmentCostPackagesPage() {
  const categories = [
    {
      title: "Cardiology",
      icon: HeartPulse,
    },
    {
      title: "Orthopedics",
      icon: Bone,
    },
    {
      title: "Neurology",
      icon: Brain,
    },
    {
      title: "IVF & Fertility",
      icon: Baby,
    },
  ];

  const packages = [
    {
      treatment: "Knee Replacement",
      hospital: "Apollo Hospital",
      price: "₹2.8 Lakh",
      savings: "Save up to ₹80,000",
    },
    {
      treatment: "Heart Bypass Surgery",
      hospital: "Fortis Hospital",
      price: "₹3.9 Lakh",
      savings: "Save up to ₹1.2 Lakh",
    },
    {
      treatment: "Hip Replacement",
      hospital: "Medanta",
      price: "₹2.5 Lakh",
      savings: "Save up to ₹70,000",
    },
  ];

  const comparisons = [
    {
      treatment: "Knee Replacement",
      average: "₹3.6 Lakh",
      medicost: "₹2.8 Lakh",
    },
    {
      treatment: "Heart Bypass",
      average: "₹5.2 Lakh",
      medicost: "₹3.9 Lakh",
    },
    {
      treatment: "Hip Replacement",
      average: "₹3.2 Lakh",
      medicost: "₹2.5 Lakh",
    },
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
      <span>Treatment Cost Packages</span>
    </div>

    {/* Heading */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Treatment Cost Packages
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Compare treatment packages from trusted hospitals, understand
      inclusions, and make informed healthcare decisions with complete
      pricing transparency.
    </p>
  </div>
</section>
      {/* SEARCH */}
      <section className="-mt-10 relative z-10">
        <div className="max-w-6xl mx-auto px-6">
          <div className="bg-white rounded-3xl shadow-xl border border-slate-200 p-6">
            <div className="grid md:grid-cols-4 gap-4">
              <div className="relative md:col-span-2">
                <Search
                  size={18}
                  className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-400"
                />

                <input
                  placeholder="Search treatment..."
                  className="w-full pl-11 pr-4 py-3 border rounded-xl outline-none"
                />
              </div>

              <select className="border rounded-xl px-4 py-3">
                <option>Select Category</option>
                <option>Cardiology</option>
                <option>Orthopedics</option>
                <option>Neurology</option>
              </select>

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl font-semibold">
                Search
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* CATEGORIES */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          <h2 className="text-5xl font-bold">
            Popular Treatment Categories
          </h2>
        </div>

        <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
          {categories.map((item) => {
            const Icon = item.icon;

            return (
              <div
                key={item.title}
                className="rounded-3xl border border-slate-200 p-8 hover:shadow-xl transition-all"
              >
                <div className="w-16 h-16 rounded-2xl bg-[var(--color-brand-cream)] flex items-center justify-center">
                  <Icon
                    size={30}
                    className="text-[var(--color-brand-navy)]"
                  />
                </div>

                <h3 className="mt-6 text-xl font-bold">
                  {item.title}
                </h3>
              </div>
            );
          })}
        </div>
      </section>

      {/* PACKAGES */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-center text-5xl font-bold">
            Featured Treatment Packages
          </h2>

          <div className="grid lg:grid-cols-3 gap-8 mt-16">
            {packages.map((pkg) => (
              <div
                key={pkg.treatment}
                className="bg-white rounded-3xl border border-slate-200 overflow-hidden hover:shadow-xl transition-all"
              >
                <div className="bg-[var(--color-brand-navy)] p-8">
                  <h3 className="text-2xl font-bold text-white">
                    {pkg.treatment}
                  </h3>
                </div>

                <div className="p-8">
                  <div className="flex items-center gap-3 text-slate-600">
                    <Building2 size={18} />
                    {pkg.hospital}
                  </div>

                  <div className="flex items-center gap-3 mt-5 text-[var(--color-brand-red)]">
                    <IndianRupee size={18} />
                    <span className="font-bold text-2xl">
                      {pkg.price}
                    </span>
                  </div>

                  <div className="flex items-center gap-2 mt-4 text-green-600">
                    <BadgePercent size={18} />
                    {pkg.savings}
                  </div>

                  <ul className="space-y-3 mt-8">
                    <li className="flex items-center gap-2">
                      <CheckCircle2 size={18} />
                      Hospital Stay Included
                    </li>

                    <li className="flex items-center gap-2">
                      <CheckCircle2 size={18} />
                      Doctor Consultation
                    </li>

                    <li className="flex items-center gap-2">
                      <CheckCircle2 size={18} />
                      Basic Diagnostics
                    </li>
                  </ul>

                  <button className="w-full mt-8 bg-[var(--color-brand-red)] text-white py-3 rounded-xl font-medium">
                    View Package
                  </button>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* COMPARISON */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          <h2 className="text-5xl font-bold">
            Treatment Cost Comparison
          </h2>
        </div>

        <div className="mt-16 overflow-hidden rounded-3xl border border-slate-200">
         <table className="w-full">
  <thead className="bg-[var(--color-brand-navy)] text-white text-xl">
    <tr>
      <th className="text-center p-5">Treatment</th>
      <th className="text-center p-5">Market Average</th>
      <th className="text-center p-5">Medicost Packages</th>
    </tr>
  </thead>

  <tbody>
    {comparisons.map((item) => (
      <tr
        key={item.treatment}
        className="border-b border-slate-200"
      >
        <td className="p-5 font-semibold text-center">
          {item.treatment}
        </td>

        <td className="p-5 text-slate-600 text-center">
          {item.average}
        </td>

        <td className="p-5 text-green-600 font-bold text-center">
          {item.medicost}
        </td>
      </tr>
    ))}
  </tbody>
</table>
        </div>
      </section>

      {/* BENEFITS */}
      <section className="bg-[var(--color-brand-cream)] py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-center text-5xl font-bold text-[var(--color-brand-navy)]">
            Why Compare Through Medicost?
          </h2>

          <div className="grid md:grid-cols-3 gap-8 mt-16">
            <div className="bg-white rounded-3xl p-8">
              <ShieldCheck className="text-[var(--color-brand-red)]" />
              <h3 className="font-bold text-2xl mt-5">
                Verified Hospitals
              </h3>
              <p className="mt-3 text-slate-600 text-xl">
                Compare packages from trusted healthcare providers.
              </p>
            </div>

            <div className="bg-white rounded-3xl p-8">
              <IndianRupee className="text-[var(--color-brand-red)]" />
              <h3 className="font-bold text-2xl mt-5">
                Transparent Pricing
              </h3>
              <p className="mt-3 text-slate-600 text-xl">
                No hidden costs or unexpected charges.
              </p>
            </div>

            <div className="bg-white rounded-3xl p-8">
              <BadgePercent className="text-[var(--color-brand-red)]" />
              <h3 className="font-bold text-2xl mt-5">
                Better Savings
              </h3>
              <p className="mt-3 text-slate-600 text-xl">
                Compare options and choose the best value.
              </p>
            </div>
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="bg-white py-20">
        <div className="w-full mx-auto px-6 text-center">
          <h2 className="text-5xl font-bold">
            Need a Personalized Treatment Quote?
          </h2>

          <p className="mt-5 text-xl">
            Share your treatment requirement and receive
            customized package recommendations from hospitals.
          </p>

          <button className="mt-8 px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold inline-flex items-center gap-2">
            Request Quote
            <ArrowRight size={18} />
          </button>
        </div>
      </section>
    </div>
  );
}