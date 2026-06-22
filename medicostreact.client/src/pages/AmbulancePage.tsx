import {
  Ambulance,
  Phone,
  Clock3,
  ShieldCheck,
  HeartPulse,
  Plane,
  ArrowRight,
  MapPin,
  Activity,
  CheckCircle2,
  Siren,
  Home
} from "lucide-react";

export default function AmbulancePage() {
  const services = [
    {
      title: "Emergency Ambulance",
      icon: Ambulance,
      desc: "Quick emergency response and patient transport.",
    },
    {
      title: "ICU Ambulance",
      icon: Activity,
      desc: "Advanced life-support equipped ambulances.",
    },
    {
      title: "Ventilator Ambulance",
      icon: HeartPulse,
      desc: "Critical care transport with ventilator support.",
    },
    {
      title: "Air Ambulance",
      icon: Plane,
      desc: "Long-distance emergency medical transportation.",
    },
  ];

  const benefits = [
    "24x7 Emergency Support",
    "Trained Medical Staff",
    "GPS Enabled Tracking",
    "Advanced Life Support Equipment",
    "Nationwide Coverage",
    "Fast Response Time",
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
      <span>Ambulance Services</span>
    </div>

    {/* Badge */}
    <div className="mt-6 inline-flex items-center gap-2 px-4 py-2 rounded-full bg-red-500/20 text-red-200">
      <Siren size={16} />
      Emergency Response Available 24×7
    </div>

    {/* Heading */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Ambulance Services
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Fast, reliable, and medically equipped ambulance services for
      emergency response, patient transfers, and critical care
      transportation.
    </p>
  </div>
</section>1
      {/* QUICK BOOKING */}
      <section className="-mt-12 relative z-10">
        <div className="max-w-6xl mx-auto px-6">
          <div className="bg-white rounded-3xl shadow-2xl border border-slate-200 p-8">
            <div className="grid lg:grid-cols-4 gap-4">
              <input
                placeholder="Pickup Location"
                className="border rounded-xl px-4 py-3"
              />

              <input
                placeholder="Destination"
                className="border rounded-xl px-4 py-3"
              />

              <select className="border rounded-xl px-4 py-3">
                <option>Ambulance Type</option>
                <option>Basic Ambulance</option>
                <option>ICU Ambulance</option>
                <option>Ventilator Ambulance</option>
                <option>Air Ambulance</option>
              </select>

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl font-semibold">
                Book Now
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
            Ambulance Solutions
          </h2>
        </div>

        <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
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

                <p className="mt-3 text-slate-600 text-xl">
                  {service.desc}
                </p>
              </div>
            );
          })}
        </div>
      </section>

      {/* WHY CHOOSE */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-10">
          <div className="grid lg:grid-cols-2 gap-16 items-center">
            <div>
              <span className="text-[var(--color-brand-red)] font-semibold">
                WHY MEDICOST
              </span>

              <h2 className="text-5xl font-bold mt-4">
                Trusted Emergency
                Transportation
              </h2>

              <p className="mt-6 text-slate-600 text-xl">
                Our ambulance network ensures safe and
                rapid transportation with professional
                medical support and advanced equipment.
              </p>

              <div className="grid sm:grid-cols-2 gap-4 mt-10 text-center">
                {benefits.map((item) => (
                  <div
                    key={item}
                    className="flex items-center gap-3"
                  >
                    <CheckCircle2
                      className="text-green-600"
                      size={20}
                    />

                    <span>{item}</span>
                  </div>
                ))}
              </div>
            </div>

            <div className="bg-white rounded-[32px] p-10 shadow-xl">
              <div className="space-y-8">
                <div className="flex gap-4">
                  <Phone
                    className="text-[var(--color-brand-red)]"
                    size={28}
                  />

                  <div>
                    <h3 className="font-bold text-xl">
                      Emergency Helpline
                    </h3>

                    <p className="text-slate-600 mt-1">
                      Immediate ambulance assistance.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <Clock3
                    className="text-[var(--color-brand-red)]"
                    size={28}
                  />

                  <div>
                    <h3 className="font-bold text-xl">
                      Quick Dispatch
                    </h3>

                    <p className="text-slate-600 mt-1">
                      Rapid ambulance deployment.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <ShieldCheck
                    className="text-[var(--color-brand-red)]"
                    size={28}
                  />

                  <div>
                    <h3 className="font-bold text-xl">
                      Certified Teams
                    </h3>

                    <p className="text-slate-600 mt-1">
                      Trained paramedics and staff.
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* COVERAGE */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          <h2 className="text-5xl font-bold">
            Service Coverage
          </h2>

          <p className="mt-4 text-slate-600 text-xl">
            Available across major cities and healthcare hubs.
          </p>
        </div>

        <div className="grid md:grid-cols-3 lg:grid-cols-6 gap-4 mt-16">
          {[
            "Delhi",
            "Mumbai",
            "Chandigarh",
            "Bangalore",
            "Hyderabad",
            "Chennai",
          ].map((city) => (
            <div
              key={city}
              className="border border-slate-200 rounded-2xl p-5 text-center hover:bg-slate-50"
            >
              <MapPin
                size={20}
                className="mx-auto mb-2 text-[var(--color-brand-red)]"
              />
              <p className="text-xl">{city}</p>
            </div>
          ))}
        </div>
      </section>

      {/* CTA */}
      <section className="py-14">
        <div className="max-w-4xl mx-auto px-6 text-center">
          <Ambulance
            size={60}
            className="mx-auto"
          />

          <h2 className="mt-6 text-5xl font-bold">
            Need an Ambulance?
          </h2>

          <p className="mt-5 text-lg">
            Get immediate assistance for emergency transportation
            and patient transfers with Medicost Ambulance Services.
          </p>

          <div className="flex flex-wrap justify-center gap-4 mt-10">
            <button className="px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold inline-flex items-center gap-2">
              Call Now
              <Phone size={18} />
            </button>

            <button className="px-8 py-4 rounded-xl bg-white text-[var(--color-brand-navy)] font-semibold inline-flex items-center gap-2">
              Book Online
              <ArrowRight size={18} />
            </button>
          </div>
        </div>
      </section>
    </div>
  );
}