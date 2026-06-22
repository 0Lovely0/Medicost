import { useState } from "react";
import { Home, User, Mail, Phone } from "lucide-react";
import { Link } from "react-router-dom";

const PatientRegister = () => {
  const [formData, setFormData] = useState({
    fullName: "", email: "", phone: "", password: "",
    confirmPassword: "", address: "", dob: "", age: "", sex: ""
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  // Helper to create labeled inputs
  const FormField = ({ label, children }: { label: string; children: React.ReactNode }) => (
    <div className="flex flex-col gap-1.5">
      <label className="text-sm font-semibold text-gray-700 ml-1">{label}</label>
      {children}
    </div>
  );

  return (
    <div className="min-h-screen bg-gray-50 pb-12">
      {/* Hero Header */}
      <div className="relative w-full h-[300px] flex items-center justify-center overflow-hidden">
        <img src="https://images.pexels.com/photos/4098151/pexels-photo-4098151.jpeg" className="absolute inset-0 w-full h-full object-cover" />
        <div className="absolute inset-0 bg-black/60" />
        <div className="relative z-10 text-center text-white px-4">
          <div className="flex items-center justify-center gap-2 text-sm mb-2 opacity-80"><Home size={16} /> / Patient Registration</div>
          <h1 className="text-4xl font-bold mb-2">Patient Registration</h1>
        </div>
      </div>

      {/* Registration Card */}
      <div className="w-full mx-auto bg-white p-8 rounded-3xl shadow-xl border border-gray-100 relative z-20">
        <form className="space-y-6">
          <h2 className="text-xl font-bold text-gray-800 border-b pb-4">Personal Details</h2>
          
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <FormField label="Full Name">
              <div className="relative">
                <User className="absolute left-3 top-3.5 text-gray-400" size={18} />
                <input name="fullName" onChange={handleChange} className="w-full p-3 pl-10 rounded-xl border border-gray-300 outline-none" />
              </div>
            </FormField>

            <FormField label="Email Address">
              <div className="relative">
                <Mail className="absolute left-3 top-3.5 text-gray-400" size={18} />
                <input name="email" type="email" onChange={handleChange} className="w-full p-3 pl-10 rounded-xl border border-gray-300 outline-none" />
              </div>
            </FormField>

            <FormField label="Mobile Number">
              <div className="relative">
                <Phone className="absolute left-3 top-3.5 text-gray-400" size={18} />
                <input name="phone" type="tel" onChange={handleChange} className="w-full p-3 pl-10 rounded-xl border border-gray-300 outline-none" />
              </div>
            </FormField>

            <FormField label="Date of Birth">
              <input name="dob" type="date" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>

            <FormField label="Age">
              <input name="age" type="number" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>

            <FormField label="Sex">
              <select name="sex" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none">
                <option value="">Select</option>
                <option value="male">Male</option>
                <option value="female">Female</option>
                <option value="other">Other</option>
              </select>
            </FormField>
          </div>

          <FormField label="Residential Address">
            <textarea name="address" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 h-24 outline-none"></textarea>
          </FormField>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <FormField label="Password">
              <input name="password" type="password" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
            <FormField label="Confirm Password">
              <input name="confirmPassword" type="password" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
          </div>

          <button className="w-full bg-gradient-to-r from-blue-600 to-purple-600 text-white py-4 rounded-xl font-bold hover:opacity-90 transition">
            Register as Patient
          </button>
        </form>
      </div>
    </div>
  );
};

export default PatientRegister;