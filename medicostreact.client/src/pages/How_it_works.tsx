import {
  Search,
  GitCompare,
  CheckCircle2,
  HeartHandshake,
  Home
} from "lucide-react";

export default function HowItWorksPage() {
  const steps = [
    {
      icon: Search,
      step: "01",
      title: "Search",
      description:
        "Browse healthcare services, hospitals, and treatment information through our easy-to-use platform.",
    },
    {
      icon: GitCompare,
      step: "02",
      title: "Compare",
      description:
        "Compare available healthcare options, services, and important details to better understand your choices.",
    },
    {
      icon: CheckCircle2,
      step: "03",
      title: "Choose",
      description:
        "Select the healthcare solution that best fits your requirements and preferences.",
    },
    {
      icon: HeartHandshake,
      step: "04",
      title: "Connect",
      description:
        "Take the next step by connecting with the healthcare provider for further information and assistance.",
    },
  ];

  return (
    <div className="bg-white">
      {/* Hero */}
   {/* Hero */}
<section
  className="relative h-[400px] md:h-[450px] flex items-center justify-center bg-cover bg-center"
  style={{
    backgroundImage:
      "url('/background.jpeg')", // replace with your image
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
      <span>How It Works</span>
    </div>

    {/* Heading */}
   <h1 className="mt-8 text-6xl md:text-8xl font-bold text-white tracking-tight">
      How It Works
    </h1>

    {/* Subtitle */}
    <p className="mt-6 max-w-4xl mx-auto text-lg md:text-2xl text-white/90">
      Medicost helps you discover, compare, and connect with healthcare
      options through a simple and transparent process.
    </p>
  </div>
</section>

      {/* Steps */}
      <section className="py-24">
        <div className="w-full mx-auto px-6 lg:px-8">
          <div className="text-center">
            <h2 className="text-5xl font-bold text-slate-900">
              Four Simple Steps
            </h2>

            <p className="mt-4 text-slate-600 text-xl">
              Making healthcare decisions shouldn't be complicated.
            </p>
          </div>

          <div className="mt-20 grid gap-8 md:grid-cols-2 xl:grid-cols-4">
            {steps.map((item, index) => {
              const Icon = item.icon;

              return (
                <div
                  key={index}
                  className="relative bg-white rounded-3xl border border-slate-200 p-8 shadow-sm hover:shadow-xl transition-all duration-300"
                >
                  <div className="absolute right-6 top-6 text-5xl font-bold text-slate-100">
                    {item.step}
                  </div>

                  <div className="w-16 h-16 rounded-2xl bg-[var(--color-brand-cream)] flex items-center justify-center">
                    <Icon
                      size={30}
                      className="text-[var(--color-brand-navy)]"
                    />
                  </div>

                  <h3 className="mt-6 text-4xl font-bold text-slate-900">
                    {item.title}
                  </h3>

                  <p className="mt-4 text-slate-600 leading-7 text-xl">
                    {item.description}
                  </p>
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {/* Process Timeline */}
      <section className="bg-slate-50 py-24">
        <div className="w-full mx-auto px-6">
          <div className="rounded-[32px] bg-white border border-slate-200 p-10 md:p-14">
            <h2 className="text-5xl font-bold text-center text-slate-900">
              Your Healthcare Journey
            </h2>

            <div className="mt-16 flex flex-col md:flex-row items-center justify-between gap-8">
              {["Search", "Compare", "Choose", "Connect"].map(
                (step, index) => (
                  <div
                    key={step}
                    className="flex flex-col items-center"
                  >
                    <div className="w-14 h-14 rounded-full bg-[var(--color-brand-navy)] text-white flex items-center justify-center font-bold">
                      {index + 1}
                    </div>

                    <p className="mt-4 font-semibold text-slate-800 text-xl">
                      {step}
                    </p>
                  </div>
                )
              )}
            </div>
          </div>
        </div>
      </section>

      {/* Benefits */}
      <section className="py-24">
        <div className="w-fullmx-auto px-6">
          <div className="rounded-[32px] bg-[var(--color-brand-cream)] p-12">
            <h2 className="text-5xl font-bold text-[var(--color-brand-navy)] text-center">
              Why Use Medicost?
            </h2>

            <div className="mt-12 grid md:grid-cols-3 gap-8">
              <div className="bg-white rounded-2xl p-8">
                <h3 className="font-bold text-2xl text-slate-900">
                  Transparent Information
                </h3>

                <p className="mt-3 text-slate-600 text-xl">
                  Access healthcare information in a clear and understandable
                  format.
                </p>
              </div>

              <div className="bg-white rounded-2xl p-8">
                <h3 className="font-bold text-xl text-slate-900">
                  Easy Comparison
                </h3>

                <p className="mt-3 text-slate-600">
                  Evaluate different healthcare options efficiently.
                </p>
              </div>

              <div className="bg-white rounded-2xl p-8">
                <h3 className="font-bold text-xl text-slate-900">
                  Better Decisions
                </h3>

                <p className="mt-3 text-slate-600">
                  Make informed healthcare choices with confidence.
                </p>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}