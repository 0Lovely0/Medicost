import { useState, useEffect } from "react";
import { Search, ChevronLeft, ChevronRight } from "lucide-react";
import { motion, AnimatePresence } from "framer-motion";
import { Link } from "react-router-dom";

interface CarouselItem {
  title: string;
  img: string;
}

const SearchSection = () => {
  const [index, setIndex] = useState(0);

  const carouselItems: CarouselItem[] = [
    {
      title: "Compare Treatment Costs Globally",
      img: "https://images.pexels.com/photos/1595241/pexels-photo-1595241.jpeg",
    },
    {
      title: "Worldwide Network",
      img: "https://images.pexels.com/photos/2104587/pexels-photo-2104587.jpeg",
    },
    {
      title: "Discover Best Healthcare Providers Under Your Budget",
      img: "https://images.pexels.com/photos/40568/medical-appointment-doctor-healthcare-40568.jpeg",
    },
    {
      title: "Highest Quality Healthcare",
      img: "https://images.pexels.com/photos/1170979/pexels-photo-1170979.jpeg",
    },
  ];

  useEffect(() => {
    const timer = setInterval(() => {
      setIndex((prev) => (prev + 1) % carouselItems.length);
    }, 4000);

    return () => clearInterval(timer);
  }, [carouselItems.length]);

  const nextSlide = () =>
    setIndex((prev) => (prev + 1) % carouselItems.length);

  const prevSlide = () =>
    setIndex(
      (prev) => (prev - 1 + carouselItems.length) % carouselItems.length,
    );

  return (
    <div className="w-full">
      {/* Hero Section */}
      <section className="w-full mt-5 flex flex-col items-center gap-y-8 overflow-hidden pb-5">
        {/* Navbar */}
        <div className="w-full max-w-5xl px-4 flex justify-between items-center gap-2">
          <Link to="/join"
            className="w-28 sm:w-32 md:w-40 text-center text-red-600 border border-red-800 py-2 sm:py-3 rounded-full hover:text-white hover:bg-red-700 transition font-semibold text-sm sm:text-base"
          >
            Join Network
          </Link>

          <a href="/">
            <img
              src="/logo.jpeg"
              className="h-10 w-10 sm:h-12 sm:w-12 md:h-20 md:w-20 rounded-full border border-gray-300"
              alt="MediCost"
            />
          </a>

          <Link to ="/patientlogin"
            className="w-28 sm:w-32 md:w-40 text-center text-red-600 border border-red-800 py-2 sm:py-3 rounded-full hover:text-white hover:bg-red-700 transition font-semibold text-sm sm:text-base"
          >
            Patient Login
          </Link>
        </div>

        {/* Search Form */}
        <div className="w-full max-w-5xl px-4 mt-5">
          <form className="bg-white/20 border border-gray-300 rounded-3xl flex flex-col lg:flex-row gap-2 p-1">
            <select className="w-full flex-1 p-3 bg-transparent border-none focus:ring-0 cursor-pointer text-sm md:text-base">
              <option>Select Country</option>
              <option>India</option>
              <option>USA</option>
              <option>UK</option>
              <option>Germany</option>
            </select>

            <select className="w-full flex-1 p-3 bg-transparent border-none focus:ring-0 cursor-pointer text-sm md:text-base">
              <option>Select Procedure</option>
              <option>Hair Transplant</option>
              <option>Knee Replacement</option>
              <option>Dental Implant</option>
              <option>LASIK Surgery</option>
            </select>

            <select className="w-full flex-1 p-3 bg-transparent border-none focus:ring-0 cursor-pointer text-sm md:text-base">
              <option>Select Budget</option>
              <option>Below $1000</option>
              <option>$1000-$3000</option>
              <option>$3000-$5000</option>
              <option>Above $5000</option>
            </select>

            <button
              type="submit"
              className="bg-gradient-to-r from-[#5865f2] to-[#a855f7] text-white px-6 roundedr-r-full lg:rounded-r-full flex items-center justify-center hover:opacity-90 transition font-semibold"
            >
              <Search size={18} className="mr-2" />
              Search
            </button>
          </form>
        </div>

        {/* Heading */}
        <h1 className="text-xl sm:text-2xl md:text-3xl font-bold text-black tracking-tight text-center px-4">
          Find Affordable Healthcare Worldwide with MediCost
        </h1>

        {/* Responsive Video Section */}
        <div className="w-full">
          <div className="w-full overflow-hidden border border-gray-100 h-[220px] sm:h-[300px] md:h-[400px] lg:h-[500px]">
            <video
              autoPlay
              muted
              loop
              playsInline
              className="w-full h-full object-cover"
            >
              <source src="/Medicost-video.mp4" type="video/mp4" />
            </video>
          </div>
        </div>
      </section>

      {/* Slider Section */}
      <section className="w-full h-[250px] sm:h-[320px] md:h-[400px] bg-black relative overflow-hidden flex items-center justify-center mt-5">
        <button
          onClick={prevSlide}
          className="absolute left-0 z-20 h-16 w-10 sm:h-20 sm:w-12 md:h-24 md:w-12 bg-red-700 flex items-center justify-center text-white hover:bg-red-800 transition"
        >
          <ChevronLeft size={28} />
        </button>

        <div className="relative w-full h-full">
          <AnimatePresence mode="wait">
            <motion.div
              key={index}
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              transition={{ duration: 0.5 }}
              className="absolute inset-0 bg-cover bg-center"
              style={{
                backgroundImage: `url(${carouselItems[index].img})`,
              }}
            >
              <div className="absolute inset-0 bg-gradient-to-t from-black/80 to-transparent flex items-end p-4 sm:p-6 md:p-10">
                <h3 className="text-white font-bold text-lg sm:text-xl md:text-2xl max-w-3xl">
                  {carouselItems[index].title}
                </h3>
              </div>
            </motion.div>
          </AnimatePresence>
        </div>

        <button
          onClick={nextSlide}
          className="absolute right-0 z-20 h-16 w-10 sm:h-20 sm:w-12 md:h-24 md:w-12 bg-red-700 flex items-center justify-center text-white hover:bg-red-800 transition"
        >
          <ChevronRight size={28} />
        </button>
      </section>
    </div>
  );
};

export default SearchSection;