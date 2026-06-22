import { HeartPulse, ShieldCheck, Users, Target,Home } from "lucide-react";

export default function AboutPage() {
  const features = [
    {
      icon: ShieldCheck,
      title: "Trusted Information",
      description:
        "We provide transparent and reliable healthcare information to help patients make informed decisions.",
    },
    {
      icon: HeartPulse,
      title: "Healthcare Transparency",
      description:
        "Compare treatments, hospitals, and medical services with clarity and confidence.",
    },
    {
      icon: Users,
      title: "Patient First",
      description:
        "Every feature is designed to simplify the healthcare journey for patients and families.",
    },
    {
      icon: Target,
      title: "Better Decisions",
      description:
        "Helping users find quality healthcare solutions that match their needs and budget.",
    },
  ];

  return (
    <div className="bg-white">
      {/* Hero Section */}
    <section
  className="relative h-[300px] md:h-[450px] flex items-center justify-center bg-cover bg-center"
  style={{
    backgroundImage:
      "url('/background.jpeg')",
  }}
>
  <div className="absolute inset-0 bg-slate-900/70" />

  <div className="relative z-10 text-center">
    <div className="flex items-center justify-center gap-3 text-white text-xl">
      <Home size={20} strokeWidth={2} />
      <span>/</span>
      <span>About Us</span>
    </div>

    <h1 className="mt-8 text-6xl md:text-8xl font-bold text-white tracking-tight">
      About Us
    </h1>

    <p className="mt-8 text-2xl text-white/90">
      Revolutionizing healthcare accessibility worldwide
    </p>
  </div>
</section>

      {/* Mission */}
      <section className="w-full mx-auto px-6 py-24 lg:px-8">
        <div className="grid lg:grid-cols-2 gap-16 items-center">
          <div>
            <h2 className="text-5xl font-bold text-slate-900">
              Our Mission
            </h2>

            <p className="mt-6 text-slate-600 leading-8 text-xl">
             To democratize healthcare by providing transparent, accessible, and affordable medical tourism solutions that connect patients with world-class healthcare facilities globally, ensuring quality care without financial barriers.
            </p>

            <p className="mt-4 text-slate-600 leading-8 text-xl">
              We believe everyone deserves access to clear healthcare
              information so they can choose the best treatment options with
              confidence.
            </p>
          </div>

          <div className="rounded-3xl bg-[var(--color-brand-cream)] p-10">
            <h3 className="text-4xl font-bold text-[var(--color-brand-navy)]">
              Why Medicost?
            </h3>

            <ul className="mt-6 space-y-4 text-slate-700 text-3xl">
              <li>✓ Transparent healthcare information</li>
              <li>✓ Easy comparison of services</li>
              <li>✓ Trusted healthcare insights</li>
              <li>✓ Patient-focused experience</li>
              <li>✓ Reliable and accessible platform</li>
            </ul>
          </div>
        </div>
      </section>

      {/* Features */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6 lg:px-8">
          <div className="text-center">
            <h2 className="text-5xl font-bold text-slate-900">
              What We Stand For
            </h2>

            <p className="mt-4 text-slate-600 max-w-2xl mx-auto text-xl">
              Our platform is built around trust, transparency, and better
              healthcare decision-making.
            </p>
          </div>

          <div className="grid md:grid-cols-2 xl:grid-cols-4 gap-8 mt-16">
            {features.map((feature, index) => {
              const Icon = feature.icon;

              return (
                <div
                  key={index}
                  className="bg-white rounded-3xl border border-slate-200 p-8 shadow-sm hover:shadow-xl transition-all duration-300"
                >
                  <div className="w-14 h-14 rounded-2xl bg-[var(--color-brand-cream)] flex items-center justify-center">
                    <Icon
                      size={28}
                      className="text-[var(--color-brand-navy)]"
                    />
                  </div>

                  <h3 className="mt-6 text-2xl font-semibold text-slate-900">
                    {feature.title}
                  </h3>

                  <p className="mt-3 text-slate-600 leading-7 text-xl">
                    {feature.description}
                  </p>
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {/* Stats */}
      <section className="bg-[var(--color-brand-navy)] py-24">
        <div className="w-full mx-auto px-6 lg:px-8">
          <div className="grid md:grid-cols-4 gap-8">
            {[
              { value: "500+", label: "Healthcare Providers" },
              { value: "50K+", label: "Users Reached" },
              { value: "100+", label: "Medical Services" },
              { value: "24/7", label: "Information Access" },
            ].map((stat) => (
              <div
                key={stat.label}
                className="text-center bg-white/5 rounded-3xl p-8 backdrop-blur"
              >
                <h3 className="text-5xl font-bold text-[var(--color-brand-red)]">
                  {stat.value}
                </h3>

                <p className="mt-3 text-slate-300 text-xl">
                  {stat.label}
                </p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Vision */}
      <section className="w-full mx-auto px-6 py-24 lg:px-8">
        <div className="rounded-[32px] bg-[var(--color-brand-cream)] p-12 text-center">
          <h2 className="text-5xl font-bold text-[var(--color-brand-navy)]">
            Our Vision
          </h2>

          <p className="mt-6 max-w-5xl mx-auto text-slate-700 leading-8 text-xl">
          To become the world's most trusted medical tourism platform, where every individual has access to quality healthcare regardless of their location or economic status, creating a healthier and more connected world.
          </p>
        </div>
      </section>
    </div>
  );
}