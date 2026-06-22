import {
  Home,
  HeartHandshake,
  UserRound,
  Stethoscope,
  Activity,
  Bed,
  ShieldCheck,
  Clock3,
  Phone,
  ArrowRight,
  CheckCircle2,
  Star,
} from "lucide-react";

export default function HealthCareAtHomePage() {
  const services = [
    {
      title: "Nursing Care",
      icon: HeartHandshake,
      desc: "Professional nursing support in the comfort of your home.",
    },
    {
      title: "Doctor Visits",
      icon: Stethoscope,
      desc: "Qualified doctors available for home consultations.",
    },
    {
      title: "Physiotherapy",
      icon: Activity,
      desc: "Personalized rehabilitation and recovery programs.",
    },
    {
      title: "Elderly Care",
      icon: UserRound,
      desc: "Compassionate support for senior citizens.",
    },
    {
      title: "Post Surgery Care",
      icon: Bed,
      desc: "Dedicated recovery assistance after procedures.",
    },
    {
      title: "Medical Equipment",
      icon: ShieldCheck,
      desc: "Equipment rentals and healthcare devices at home.",
    },
  ];

  const steps = [
    "Choose a healthcare service",
    "Submit your requirement",
    "Medicost verifies and assigns experts",
    "Receive care at your doorstep",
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
      <span>Health Care At Home</span>
    </div>

    {/* Badge */}
    {/* <div className="mt-6 inline-flex items-center gap-2 px-4 py-2 rounded-full bg-white/10 text-[var(--color-brand-cream)]">
      <Home size={16} />
      Trusted Healthcare Delivered to Your Home
    </div> */}

    {/* Heading */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Health Care At Home
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Receive quality healthcare services without leaving your home.
      From nursing and physiotherapy to doctor consultations and
      post-surgery support.
    </p>
  </div>
</section>

      {/* QUICK FORM */}
      <section className="-mt-12 relative z-10">
        <div className="max-w-6xl mx-auto px-6">
          <div className="bg-white rounded-3xl shadow-2xl border border-slate-200 p-8">
            <div className="grid lg:grid-cols-4 gap-4">
              <input
                placeholder="Your Name"
                className="border rounded-xl px-4 py-3"
              />

              <input
                placeholder="Phone Number"
                className="border rounded-xl px-4 py-3"
              />

              <select className="border rounded-xl px-4 py-3">
                <option>Select Service</option>
                <option>Nursing Care</option>
                <option>Doctor Visit</option>
                <option>Physiotherapy</option>
                <option>Elder Care</option>
              </select>

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl font-semibold">
                Request Service
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* SERVICES */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          {/* <span className="text-[var(--color-brand-red)] font-semibold">
            OUR SERVICES
          </span> */}

          <h2 className="text-4xl md:text-5xl font-bold mt-4">
            Home Healthcare Solutions
          </h2>

          <p className="mt-5 text-slate-600 max-w-2xl mx-auto text-xl">
            Comprehensive healthcare services designed to provide
            convenience, comfort, and professional care at home.
          </p>
        </div>

        <div className="grid md:grid-cols-2 xl:grid-cols-3 gap-8 mt-16">
          {services.map((service) => {
            const Icon = service.icon;

            return (
              <div
                key={service.title}
                className="group border border-slate-200 rounded-3xl p-8 hover:shadow-xl hover:-translate-y-2 transition-all"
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

                <p className="mt-4 text-slate-600 text-lg">
                  {service.desc}
                </p>

                <button className="mt-6 text-[var(--color-brand-red)] font-semibold flex items-center gap-2">
                  Learn More
                  <ArrowRight size={16} />
                </button>
              </div>
            );
          })}
        </div>
      </section>

      {/* HOW IT WORKS */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <h2 className="text-4xl md:text-5xl font-bold">
              How It Works
            </h2>
          </div>

          <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
            {steps.map((step, index) => (
              <div
                key={step}
                className="bg-white rounded-3xl p-8 border border-slate-200 text-center"
              >
                <div className="w-14 h-14 rounded-full bg-[var(--color-brand-red)] text-white flex items-center justify-center font-bold text-xl mx-auto">
                  {index + 1}
                </div>

                <h3 className="mt-6 font-semibold text-xl">
                  {step}
                </h3>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* BENEFITS */}
      <section className="py-24 bg-[var(--color-brand-cream)]">
        <div className="w-full mx-auto px-10">
          <div className="grid lg:grid-cols-2 gap-16 items-center">
            <div>
              <h2 className="text-5xl font-bold text-[var(--color-brand-navy)]">
                Why Families Choose Medicost
              </h2>

              <div className="space-y-5 mt-10">
                {[
                  "Certified Healthcare Professionals",
                  "24×7 Assistance & Support",
                  "Affordable Home Care Plans",
                  "Trusted and Verified Staff",
                  "Personalized Patient Care",
                  "Comfort of Home Environment",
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

            <div className="bg-white rounded-[32px] p-10 shadow-xl">
              <div className="space-y-8">
                <div className="flex gap-4">
                  <ShieldCheck
                    size={28}
                    className="text-[var(--color-brand-red)]"
                  />

                  <div>
                    <h3 className="font-bold text-xl">
                      Trusted Care
                    </h3>

                    <p className="text-slate-600 mt-1">
                      Verified healthcare professionals.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <Clock3
                    size={28}
                    className="text-[var(--color-brand-red)]"
                  />

                  <div>
                    <h3 className="font-bold text-xl">
                      Flexible Scheduling
                    </h3>

                    <p className="text-slate-600 mt-1">
                      Care when you need it most.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <Star
                    size={28}
                    className="text-[var(--color-brand-red)]"
                  />

                  <div>
                    <h3 className="font-bold text-xl">
                      Quality Service
                    </h3>

                    <p className="text-slate-600 mt-1">
                      Consistent and compassionate support.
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
        <div className="w-full mx-auto px-6 text-center">
          <Home
            size={60}
            className="mx-auto "
          />

          <h2 className="mt-6 text-5xl font-bold ">
            Bring Healthcare Home
          </h2>

          <p className="mt-5  text-lg">
            Get professional healthcare support delivered
            directly to your doorstep with Medicost.
          </p>

          <div className="flex flex-wrap justify-center gap-4 mt-10">
            <button className="px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold inline-flex items-center gap-2">
              Request Care
              <ArrowRight size={18} />
            </button>

            <button className="px-8 py-4 rounded-xl bg-white text-[var(--color-brand-navy)] font-semibold inline-flex items-center gap-2">
              <Phone size={18} />
              Contact Us
            </button>
          </div>
        </div>
      </section>
    </div>
  );
}