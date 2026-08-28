import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { AuthProvider } from "./context/AuthContext";
import PrivateRoute from "./components/PrivateRoute";
import Login from "./pages/Login";
import Register from "./pages/Register";
import DoctorPortal from "./portals/DoctorPortal";
import PatientPortal from "./portals/PatientPortal";
import NursePortal from "./portals/NursePortal";
import PharmacyPortal from "./portals/PharmacyPortal";

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/doctor" element={<PrivateRoute allowedRole="Doctor"><DoctorPortal /></PrivateRoute>} />
          <Route path="/patient" element={<PrivateRoute allowedRole="Patient"><PatientPortal /></PrivateRoute>} />
          <Route path="/nurse" element={<PrivateRoute allowedRole="Nurse"><NursePortal /></PrivateRoute>} />
          <Route path="/pharmacy" element={<PrivateRoute allowedRole="Pharmacy"><PharmacyPortal /></PrivateRoute>} />
          <Route path="*" element={<Navigate to="/login" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}
