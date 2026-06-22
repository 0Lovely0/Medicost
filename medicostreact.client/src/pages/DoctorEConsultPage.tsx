import {
  Video,
  MessageCircle,
  Phone,
  Stethoscope,
  Search,
  Clock3,
  ShieldCheck,
  Calendar,
  CheckCircle2,
  ArrowRight,
  Star,
  Users,
  HeartPulse,
  FileText,
  Award,
} from "lucide-react";

export default function DoctorEConsultPage() {
  const consultationTypes = [
    {
      title: "Video Consultation",
      icon: Video,
      desc: "Face-to-face online consultation with experienced doctors.",
    },
    {
      title: "Audio Consultation",
      icon: Phone,
      desc: "Speak directly with doctors from anywhere.",
    },
    {
      title: "Chat Consultation",
      icon: MessageCircle,
      desc: "Get medical advice through secure messaging.",
    },
  ];

  const specialties = [
    "General Physician",
    "Cardiologist",
    "Dermatologist",
    "Pediatrician",
    "Gynecologist",
    "Orthopedic",
    "Neurologist",
    "Psychiatrist",
  ];

  const doctors = [
    {
      name: "Dr. Rajesh Sharma",
      specialty: "Cardiologist",
      experience: "15+ Years",
      fee: "₹499",
    },
    {
      name: "Dr. Priya Verma",
      specialty: "Dermatologist",
      experience: "12+ Years",
      fee: "₹399",
    },
    {
      name: "Dr. Amit Kapoor",
      specialty: "General Physician",
      experience: "18+ Years",
      fee: "₹299",
    },
  ];

  const stats = [
    { value: "1000+", label: "Verified Doctors" },
    { value: "24x7", label: "Availability" },
    { value: "50K+", label: "Consultations" },
    { value: "4.9★", label: "Patient Rating" },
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
            <Video size={20} />
            <span>/</span>
            <span>Doctor e-Consult</span>
          </div>

          {/* Heading */}
          <h1 className="mt-8 text-5xl md:text-7xl font-bold text-white">
            Doctor
            <span className="block text-[var(--color-brand-cream)]">
              e-Consult
            </span>
          </h1>

          {/* Subtitle */}
          <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
            Connect with qualified doctors online through video, audio, or chat
            consultations. Get medical advice, prescriptions, and follow-up care
            from the comfort of your home.
          </p>
        </div>
      </section>

      {/* SEARCH */}
      <section className="-mt-12 relative z-10">
        <div className="max-w-6xl mx-auto px-6">
          <div className="bg-white rounded-3xl shadow-2xl border border-slate-200 p-8">
            <div className="grid lg:grid-cols-4 gap-4">
              <input
                placeholder="Search Doctor"
                className="border rounded-xl px-4 py-3"
              />

              <select className="border rounded-xl px-4 py-3">
                <option>Select Specialty</option>
                {specialties.map((item) => (
                  <option key={item}>{item}</option>
                ))}
              </select>

              <select className="border rounded-xl px-4 py-3">
                <option>Consultation Type</option>
                <option>Video</option>
                <option>Audio</option>
                <option>Chat</option>
              </select>

              <button className="bg-[var(--color-brand-red)] text-white rounded-xl flex items-center justify-center gap-2 font-semibold">
                <Search size={18} />
                Find Doctor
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
              <h3 className="text-5xl font-bold text-[var(--color-brand-red)]">
                {item.value}
              </h3>
              <p className="mt-2 text-slate-600 text-xl">{item.label}</p>
            </div>
          ))}
        </div>
      </section>

      {/* CONSULTATION TYPES */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <span className="font-semibold text-[var(--color-brand-red)]">
              CONSULTATION OPTIONS
            </span>

            <h2 className="text-4xl md:text-5xl font-bold mt-4">
              Choose How You Want To Consult
            </h2>
          </div>

          <div className="grid md:grid-cols-3 gap-8 mt-16">
            {consultationTypes.map((item) => {
              const Icon = item.icon;

              return (
                <div
                  key={item.title}
                  className="bg-white rounded-3xl border border-slate-200 p-8 hover:shadow-xl transition-all"
                >
                  <div className="w-16 h-16 rounded-2xl bg-[var(--color-brand-cream)] flex items-center justify-center">
                    <Icon
                      size={30}
                      className="text-[var(--color-brand-navy)]"
                    />
                  </div>

                  <h3 className="mt-6 text-2xl font-bold">{item.title}</h3>

                  <p className="mt-4 text-slate-600 text-xl">{item.desc}</p>
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {/* SPECIALTIES */}
      <section className="py-14">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <span className="font-semibold text-[var(--color-brand-red)]">
              SPECIALISTS
            </span>

            <h2 className="text-4xl md:text-5xl font-bold mt-4">
              Consult Top Specialists
            </h2>
          </div>

          <div className="grid md:grid-cols-2 lg:grid-cols-4 gap-6 mt-16">
            {specialties.map((specialty) => (
              <div
                key={specialty}
                className="rounded-2xl border border-slate-200 p-6 hover:shadow-lg transition-all text-center"
              >
                <Stethoscope
                  size={28}
                  className="mx-auto text-[var(--color-brand-red)]"
                />

                <h3 className="text-xl mt-4">{specialty}</h3>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* FEATURED DOCTORS */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <div className="text-center">
            <h2 className="text-5xl md:text-5xl font-bold">Featured Doctors</h2>
          </div>

          <div className="grid lg:grid-cols-3 gap-8 mt-16">
            {doctors.map((doctor) => (
              <div
                key={doctor.name}
                className="bg-white rounded-3xl border border-slate-200 p-8"
              >
                <div className="w-20 h-20 rounded-full bg-[var(--color-brand-cream)] flex items-center justify-center">
                  <Users size={34} />
                </div>

                <h3 className="mt-6 text-2xl font-bold">{doctor.name}</h3>

                <p className="text-[var(--color-brand-red)] font-medium mt-1">
                  {doctor.specialty}
                </p>

                <p className="mt-4 text-slate-600">
                  Experience: {doctor.experience}
                </p>

                <p className="mt-2 text-lg font-bold">
                  Consultation Fee: {doctor.fee}
                </p>

                <button className="mt-6 w-full rounded-xl bg-[var(--color-brand-red)] py-3 text-white font-semibold">
                  Book Consultation
                </button>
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
                Why Choose Medicost e-Consult?
              </h2>

              <div className="space-y-5 mt-10">
                {[
                  "Verified & Experienced Doctors",
                  "Video, Audio & Chat Consultation",
                  "Digital Prescription Support",
                  "Quick Appointment Booking",
                  "Follow-Up Consultations",
                  "Secure Patient Records",
                ].map((item) => (
                  <div key={item} className="flex gap-3 items-center">
                    <CheckCircle2 size={20} className="text-green-600" />
                    <span>{item}</span>
                  </div>
                ))}
              </div>
            </div>

            <div className="bg-white rounded-[32px] p-10 shadow-xl">
              <div className="space-y-8">
                <div className="flex gap-4">
                  <Clock3 size={28} className="text-[var(--color-brand-red)]" />
                  <div>
                    <h3 className="font-bold text-xl">Fast Access</h3>
                    <p className="text-slate-600">
                      Consult doctors without waiting rooms.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <FileText
                    size={28}
                    className="text-[var(--color-brand-red)]"
                  />
                  <div>
                    <h3 className="font-bold text-xl">E-Prescriptions</h3>
                    <p className="text-slate-600">
                      Receive prescriptions digitally.
                    </p>
                  </div>
                </div>

                <div className="flex gap-4">
                  <Award size={28} className="text-[var(--color-brand-red)]" />
                  <div>
                    <h3 className="font-bold text-xl">Trusted Experts</h3>
                    <p className="text-slate-600">
                      Qualified specialists across disciplines.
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
        <div className="max-w-4xl mx-auto px-6 text-center">
          <HeartPulse
            size={60}
            className="mx-auto "
          />

          <h2 className="mt-6 text-5xl font-bold">
            Talk To A Doctor Today
          </h2>

          <p className="mt-5 text-xl">
            Get expert medical advice online in minutes and receive personalized
            healthcare guidance from trusted doctors.
          </p>

          <div className="flex flex-wrap justify-center gap-4 mt-10">
            <button className="px-8 py-4 rounded-xl bg-[var(--color-brand-red)] text-white font-semibold flex items-center gap-2">
              Consult Now
              <ArrowRight size={18} />
            </button>

            <button className="px-8 py-4 rounded-xl bg-white text-[var(--color-brand-navy)] font-semibold flex items-center gap-2">
              <Calendar size={18} />
              Schedule Consultation
            </button>
          </div>
        </div>
      </section>
    </div>
  );
}
