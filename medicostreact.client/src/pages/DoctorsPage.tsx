import {
  Search,
  Stethoscope,
  Star,
  Calendar,
  Award,
  MapPin,
  ArrowRight,
  ShieldCheck,
  HeartPulse,
  Brain,
  Bone,
  Home
} from "lucide-react";

export default function DoctorsPage() {
  const specialities = [
    {
      title: "Cardiology",
      icon: HeartPulse,
    },
    {
      title: "Neurology",
      icon: Brain,
    },
    {
      title: "Orthopedics",
      icon: Bone,
    },
    {
      title: "General Medicine",
      icon: Stethoscope,
    },
  ];

  const doctors = [
    {
      name: "Dr. Rajesh Sharma",
      speciality: "Cardiologist",
      experience: "18 Years",
      hospital: "Apollo Hospital",
      city: "Delhi",
    },
    {
      name: "Dr. Priya Verma",
      speciality: "Neurologist",
      experience: "14 Years",
      hospital: "Fortis Hospital",
      city: "Mumbai",
    },
    {
      name: "Dr. Amit Kapoor",
      speciality: "Orthopedic Surgeon",
      experience: "20 Years",
      hospital: "Medanta",
      city: "Gurugram",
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
      <span>Doctors</span>
    </div>

    {/* Title */}
    <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
      Find the Right Doctor
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Discover experienced specialists, compare profiles, and connect with
      trusted healthcare professionals across India.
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
                  placeholder="Search doctor, speciality..."
                  className="w-full pl-11 pr-4 py-3 border rounded-xl outline-none"
                />
              </div>

              <select className="px-4 py-3 border rounded-xl">
                <option>All Specialities</option>
                <option>Cardiology</option>
                <option>Neurology</option>
                <option>Orthopedics</option>
              </select>

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl font-semibold">
                Search
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* SPECIALITIES */}
      <section className="w-full mx-auto px-6 py-24">
        <div className="text-center">
          <h2 className="text-5xl font-bold">
            Popular Specialities
          </h2>

          <p className="mt-4 text-slate-600 text-xl">
            Connect with specialists across major medical fields.
          </p>
        </div>

        <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
          {specialities.map((item) => {
            const Icon = item.icon;

            return (
              <div
                key={item.title}
                className="border border-slate-200 rounded-3xl p-8 hover:shadow-xl transition-all"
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

      {/* DOCTORS */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-center text-5xl font-bold">
            Featured Doctors
          </h2>

          <div className="grid lg:grid-cols-3 gap-8 mt-16">
            {doctors.map((doctor) => (
              <div
                key={doctor.name}
                className="bg-white rounded-3xl overflow-hidden border border-slate-200 hover:shadow-xl transition-all"
              >
                <div className="h-64 bg-gradient-to-br from-[var(--color-brand-navy)] to-slate-800 flex items-center justify-center">
                  <div className="w-28 h-28 rounded-full bg-white/20 flex items-center justify-center">
                    <Stethoscope
                      size={50}
                      className="text-white"
                    />
                  </div>
                </div>

                <div className="p-8">
                  <h3 className="text-2xl font-bold">
                    {doctor.name}
                  </h3>

                  <p className="mt-2 text-[var(--color-brand-red)] font-medium">
                    {doctor.speciality}
                  </p>

                  <div className="space-y-3 mt-6">
                    <div className="flex items-center gap-3 text-slate-600">
                      <Award size={18} />
                      {doctor.experience} Experience
                    </div>

                    <div className="flex items-center gap-3 text-slate-600">
                      <ShieldCheck size={18} />
                      {doctor.hospital}
                    </div>

                    <div className="flex items-center gap-3 text-slate-600">
                      <MapPin size={18} />
                      {doctor.city}
                    </div>

                    <div className="flex items-center gap-3 text-amber-500">
                      <Star size={18} fill="currentColor" />
                      4.9 Rating
                    </div>
                  </div>

                  <div className="grid grid-cols-2 gap-3 mt-8">
                    <button className="py-3 rounded-xl border border-slate-200 font-medium">
                      View Profile
                    </button>

                    <button className="py-3 rounded-xl bg-[var(--color-brand-red)] text-white font-medium">
                      Consult
                    </button>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* WHY CHOOSE */}
      <section className="py-24">
        <div className="w-full mx-auto px-6">
          <h2 className="text-center text-5xl font-bold">
            Why Choose Medicost Doctors?
          </h2>

          <div className="grid md:grid-cols-3 gap-8 mt-16">
            <div className="border border-slate-200 rounded-3xl p-8">
              <ShieldCheck
                size={40}
                className="text-[var(--color-brand-red)]"
              />

              <h3 className="font-bold text-2xl mt-5">
                Verified Profiles
              </h3>

              <p className="mt-3 text-slate-600 text-xl">
                Every doctor profile is reviewed and verified.
              </p>
            </div>

            <div className="border border-slate-200 rounded-3xl p-8">
              <Award
                size={40}
                className="text-[var(--color-brand-red)]"
              />

              <h3 className="font-bold text-2xl mt-5">
                Experienced Specialists
              </h3>

              <p className="mt-3 text-slate-600 text-xl">
                Access highly experienced medical professionals.
              </p>
            </div>

            <div className="border border-slate-200 rounded-3xl p-8">
              <Calendar
                size={40}
                className="text-[var(--color-brand-red)]"
              />

              <h3 className="font-bold text-2xl mt-5">
                Easy Consultation
              </h3>

              <p className="mt-3 text-slate-600 text-xl">
                Connect and schedule consultations seamlessly.
              </p>
            </div>
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="bg-white py-20">
        <div className="max-w-4xl mx-auto px-6 text-center">
          <h2 className="text-5xl font-bold">
            Need Expert Medical Guidance?
          </h2>

          <p className="mt-5 text-xl">
            Explore verified specialists and find the right doctor
            for your healthcare journey.
          </p>

          <button className="mt-8 px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold flex items-center gap-2 mx-auto">
            Find a Doctor
            <ArrowRight size={18} />
          </button>
        </div>
      </section>
    </div>
  );
}