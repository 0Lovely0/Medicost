import React, { useEffect, useState } from "react";
import { Eye, EyeOff, User, Lock, ArrowRight } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { AxiosError } from "axios";
import { adminLogin } from "../services/authService";

const Login = () => {
  const navigate = useNavigate();

  const [showPassword, setShowPassword] = useState(false);

  const [formData, setFormData] = useState({
    username: "",
    password: "",
  });

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [userType, setUserType] = useState<"Admin" | "SuperAdmin">("Admin");
  useEffect(() => {
    const token = localStorage.getItem("token");

    if (token) {
      navigate("/admin");
    }
  }, [navigate]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData((prev) => ({
      ...prev,
      [e.target.name]: e.target.value,
    }));
  };

  const handleLogin = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    setError("");
    setLoading(true);

    try {
      const result = await adminLogin({
        username: formData.username,
        password: formData.password,
        type: userType,
        rememberMe: true,
      });
      if (result.success) {
        localStorage.setItem("token", result.token);

        localStorage.setItem("user", JSON.stringify(result.data));

        navigate("/admin");
        return;
      }

      setError("Invalid username or password");
    } catch (error) {
      const err = error as AxiosError<{
        message?: string;
      }>;

      setError(
        err.response?.data?.message || "Unable to login. Please try again.",
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex bg-white">
      {" "}
      <div className="flex-1 flex items-center justify-center p-8 lg:p-16">
        {" "}
        <div className="w-full max-w-md space-y-10">
          {" "}
          <div className="space-y-2">
            {" "}
            <h1 className="text-4xl font-extrabold text-slate-900 tracking-tight">
              Login{" "}
            </h1>
            <p className="text-slate-500">
              Welcome back! Please enter your details.
            </p>
          </div>
          <form className="space-y-6" onSubmit={handleLogin}>
            <div className="space-y-4">
              {/* Username */}
              <div>
                <label className="text-xs font-bold text-slate-400 uppercase tracking-wider ml-1 mb-1 block">
                  Username
                </label>

                <div className="flex items-center bg-slate-50 border-b-2 border-slate-200 focus-within:border-indigo-600 transition-colors">
                  <User className="ml-3 text-slate-400" size={20} />

                  <input
                    type="text"
                    name="username"
                    value={formData.username}
                    onChange={handleChange}
                    className="w-full bg-transparent py-3 px-3 outline-none text-slate-700"
                    placeholder="Enter username"
                    required
                  />
                </div>
              </div>

              {/* Password */}
              <div>
                <label className="text-xs font-bold text-slate-400 uppercase tracking-wider ml-1 mb-1 block">
                  Password
                </label>

                <div className="flex items-center bg-slate-50 border-b-2 border-slate-200 focus-within:border-indigo-600 transition-colors">
                  <Lock className="ml-3 text-slate-400" size={20} />

                  <input
                    type={showPassword ? "text" : "password"}
                    name="password"
                    value={formData.password}
                    onChange={handleChange}
                    className="w-full bg-transparent py-3 px-3 outline-none text-slate-700"
                    placeholder="Enter password"
                    required
                  />

                  <button
                    type="button"
                    onClick={() => setShowPassword(!showPassword)}
                    className="p-3 text-slate-400 hover:text-indigo-600"
                  >
                    {showPassword ? <EyeOff size={20} /> : <Eye size={20} />}
                  </button>
                </div>
              </div>
              {/* Login Type */}
<div>
  <label className="text-xs font-bold text-slate-400 uppercase tracking-wider ml-1 mb-1 block">
    Login Type
  </label>

  <select
    value={userType}
    onChange={(e) =>
      setUserType(e.target.value as "Admin" | "SuperAdmin")
    }
    className="w-full bg-slate-50 border-b-2 border-slate-200 py-3 px-3 outline-none text-slate-700 focus:border-indigo-600"
  >
    <option value="Admin">Admin</option>
    <option value="SuperAdmin">Super Admin</option>
  </select>
</div>
            </div>

            {error && (
              <div className="text-sm text-red-500 bg-red-50 border border-red-200 rounded-lg p-3">
                {error}
              </div>
            )}

            <button
              type="submit"
              disabled={loading}
              className="w-full bg-slate-900 text-white py-4 rounded-xl font-bold flex items-center justify-center gap-2 hover:bg-indigo-600 transition-all duration-300 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {loading ? (
                "Signing In..."
              ) : (
                <>
                  Sign In
                  <ArrowRight size={18} />
                </>
              )}
            </button>
          </form>
        </div>
      </div>
      {/* Right Section */}
      <div className="hidden lg:flex flex-1 bg-slate-900 relative overflow-hidden items-center justify-center">
        <div className="absolute top-0 right-0 w-[500px] h-[500px] bg-indigo-500 rounded-full blur-[120px] opacity-20 -translate-y-1/2 translate-x-1/3"></div>

        <div className="absolute bottom-0 left-0 w-[400px] h-[400px] bg-blue-500 rounded-full blur-[100px] opacity-20 translate-y-1/2 -translate-x-1/4"></div>

        <div className="relative z-10 text-white p-20 text-center">
          <div className="w-24 h-24 rounded-full flex items-center justify-center mx-auto mb-10 overflow-hidden">
            <img
              src="/logo.jpeg"
              alt="Medicost Logo"
              className="w-16 h-16 object-contain"
            />
          </div>

          <h2 className="text-4xl font-bold mb-6">MediCost Admin</h2>

          <p className="text-indigo-200 text-lg leading-relaxed max-w-sm">
            Empowering healthcare management through streamlined digital
            solutions.
          </p>
        </div>
      </div>
    </div>
  );
};

export default Login;
