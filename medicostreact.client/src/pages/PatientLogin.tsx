import { useState } from "react";
import { Home, Mail, Lock } from "lucide-react";
import { Link } from "react-router-dom";

const PatientLogin = () => {
  const [formData, setFormData] = useState({ email: "", password: "" });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  return (
    <div className="min-h-screen bg-gray-50 pb-12">
      {/* Hero Header (Consistent with Registration) */}
      <div className="relative w-full h-[300px] flex items-center justify-center overflow-hidden">
        <img 
          src="https://images.pexels.com/photos/4098151/pexels-photo-4098151.jpeg" 
          className="absolute inset-0 w-full h-full object-cover" 
          alt="Healthcare background"
        />
        <div className="absolute inset-0 bg-black/60" />
        <div className="relative z-10 text-center text-white px-4">
          <div className="flex items-center justify-center gap-2 text-sm mb-2 opacity-80">
            <Home size={16} /> / Patient Login
          </div>
          <h1 className="text-4xl font-bold mb-2">Patient Login</h1>
          <p className="text-lg">Access your health records and services securely</p>
        </div>
      </div>

      {/* Login Card */}
      <div className="w-full mx-auto bg-white p-8 rounded-3xl border border-gray-100 relative z-20">
        <div className="text-center mb-8">
          <h2 className="text-2xl font-bold text-gray-800">Welcome Back</h2>
          <p className="text-gray-500 text-sm">Please sign in to your account</p>
        </div>

        <form className="space-y-5">
          {/* Email Input */}
          <div className="relative">
            <Mail className="absolute left-3 top-3.5 text-gray-400" size={18} />
            <input 
              name="email" 
              type="email" 
              onChange={handleChange} 
              placeholder="Email Address" 
              className="w-full p-3 pl-10 rounded-xl border border-gray-300 focus:ring-2 focus:ring-blue-500 outline-none" 
            />
          </div>

          {/* Password Input */}
          <div className="relative">
            <Lock className="absolute left-3 top-3.5 text-gray-400" size={18} />
            <input 
              name="password" 
              type="password" 
              onChange={handleChange} 
              placeholder="Password" 
              className="w-full p-3 pl-10 rounded-xl border border-gray-300 focus:ring-2 focus:ring-blue-500 outline-none" 
            />
          </div>

          <div className="flex justify-between items-center text-sm">
            <label className="flex items-center gap-2 text-gray-600">
              <input type="checkbox" className="rounded" /> Remember me
            </label>
            <a href="#" className="text-blue-600 hover:underline">Forgot Password?</a>
          </div>

          <button 
            type="submit" 
            className="w-full bg-gradient-to-r from-blue-600 to-purple-600 text-white py-3 rounded-xl font-bold hover:opacity-90 transition"
          >
            Sign In
          </button>
        </form>

        <p className="text-center text-gray-600 text-sm mt-6">
          Don't have an account?{" "} 
          <Link to="/patientregister" className="text-blue-600 font-bold hover:underline">Register here</Link>
        </p>
      </div>
    </div>
  );
};

export default PatientLogin;