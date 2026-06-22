import { BrowserRouter, Routes, Route } from "react-router-dom";

import HomeLayout from "./components/layout/homeLayout";
import AdminLayout from "./components/layout/AdminLayout";

// Public Pages
import SearchSection from "./components/home/SearchSection";
import JoinMetwork from "./pages/JoinNetwork";
import PatienLoginPage from "./pages/PatientLogin";
import PatientRegisterPage from "./pages/PatientRegister";
import AboutusPage from "./pages/AboutUs";
import HowItWorksPage from "./pages/How_it_works";
import HospitalsPage from "./pages/Hospitals";
import DiagnosticCenterPage from "./pages/DiagnosticCenterPage";
import ClinicalLabPage from "./pages/ClinicalLabPage";
import DoctorsPage from "./pages/DoctorsPage";
import TreatmentCostPackagesPage from "./pages/TreatmentCostPackagesPage";
import AmbulancePage from "./pages/AmbulancePage";
import HealthCareAtHomePage from "./pages/HealthCareAtHomePage";
import HealthInsurancePage from "./pages/HealthInsurancePage";
import FreeTreatmentPage from "./pages/FreeTreatmentPage";
import DoctorEConsultPage from "./pages/DoctorEConsultPage";

// Admin Pages
import AdminLogin from "./admin/login";
import Dashboard from "./admin/pages/Dashboard";
import ManageRoles from "./admin/pages/ManageUserRole";
import ManageClients from "./admin/pages/ManageClients";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* PUBLIC WEBSITE */}
        <Route element={<HomeLayout />}>
          <Route path="/" element={<SearchSection />} />
          <Route path="/join" element={<JoinMetwork />} />
          <Route path="/patientlogin" element={<PatienLoginPage />} />
          <Route path="/patientregister" element={<PatientRegisterPage />} />
          <Route path="/about" element={<AboutusPage />} />
          <Route path="/how-it-works" element={<HowItWorksPage />} />
          <Route path="/hospitals" element={<HospitalsPage />} />
          <Route path="/diagnostic-center" element={<DiagnosticCenterPage />} />
          <Route path="/clinical-lab" element={<ClinicalLabPage />} />
          <Route path="/doctors" element={<DoctorsPage />} />
          <Route path="/packages" element={<TreatmentCostPackagesPage />} />
          <Route path="/ambulance" element={<AmbulancePage />} />
          <Route
            path="/health-care-at-home"
            element={<HealthCareAtHomePage />}
          />
          <Route path="/health-insurance" element={<HealthInsurancePage />} />
          <Route path="/free-service" element={<FreeTreatmentPage />} />
          <Route path="/doctor-consult" element={<DoctorEConsultPage />} />
        </Route>

        {/* ADMIN LOGIN */}
        <Route path="/login" element={<AdminLogin />} />

        {/* ADMIN PANEL */}
        <Route path="/admin/" element={<AdminLayout />}>
          <Route index element={<Dashboard />} />
          <Route path="dashboard" element={<Dashboard />} />
          <Route path="roles" element={<ManageRoles />} />
          <Route path="clients" element={<ManageClients />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
