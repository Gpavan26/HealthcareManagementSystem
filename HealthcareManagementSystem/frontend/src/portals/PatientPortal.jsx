import { useEffect, useState } from "react";
import axiosClient from "../api/axiosClient";
import { useAuth } from "../context/AuthContext";
import { createClinicalConnection } from "../signalr/connection";

export default function PatientPortal() {
  const { user, logout } = useAuth();
  const [appointments, setAppointments] = useState([]);
  const [prescriptions, setPrescriptions] = useState([]);
  const [labOrders, setLabOrders] = useState([]);
  const [vitals, setVitals] = useState([]);
  const [form, setForm] = useState({ doctorId: "", appointmentDate: "", reason: "" });
  const [loadError, setLoadError] = useState("");

  const loadAll = async () => {
    try {
      const [a, p, l, v] = await Promise.all([
        axiosClient.get("/patient/appointments"),
        axiosClient.get("/patient/prescriptions"),
        axiosClient.get("/patient/lab-orders"),
        axiosClient.get("/patient/vitals"),
      ]);
      setAppointments(a.data);
      setPrescriptions(p.data);
      setLabOrders(l.data);
      setVitals(v.data);
      setLoadError("");
    } catch {
     // setLoadError("Could not load live data (backend not connected). You're viewing the portal layout only.");
    }
  };

  useEffect(() => {
    loadAll();
    let connection;
    try {
      connection = createClinicalConnection();
      connection.on("PrescriptionFulfilled", loadAll);
      connection.start().then(() => connection.invoke("JoinGroup", `Patient-${user.userId}`)).catch(() => {});
    } catch { /* ignore */ }
    return () => connection?.stop();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const bookAppointment = async (e) => {
    e.preventDefault();
    try {
      await axiosClient.post("/patient/appointments", {
        doctorId: Number(form.doctorId),
        appointmentDate: form.appointmentDate,
        reason: form.reason,
      });
      setForm({ doctorId: "", appointmentDate: "", reason: "" });
      loadAll();
    } catch {
      setLoadError("Could not submit - backend not connected.");
    }
  };

  return (
    <div className="portal">
      <header>
        <h1>Patient Portal — {user.fullName}</h1>
        <button onClick={logout}>Log Out</button>
      </header>

      {loadError && <p className="error" style={{ marginBottom: "1rem" }}>{loadError}</p>}

      <section>
        <h2>Book Appointment</h2>
        <form onSubmit={bookAppointment}>
          <input placeholder="Doctor ID" value={form.doctorId} onChange={(e) => setForm({ ...form, doctorId: e.target.value })} required />
          <input type="datetime-local" value={form.appointmentDate} onChange={(e) => setForm({ ...form, appointmentDate: e.target.value })} required />
          <input placeholder="Reason" value={form.reason} onChange={(e) => setForm({ ...form, reason: e.target.value })} />
          <button type="submit">Book</button>
        </form>
        <table>
          <thead><tr><th>Doctor</th><th>Date</th><th>Status</th></tr></thead>
          <tbody>
            {appointments.map((a) => (
              <tr key={a.appointmentId}>
                <td>{a.doctorName}</td>
                <td>{new Date(a.appointmentDate).toLocaleString()}</td>
                <td>{a.status}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Prescriptions</h2>
        <table>
          <thead><tr><th>Medication</th><th>Doctor</th><th>Status</th></tr></thead>
          <tbody>
            {prescriptions.map((p) => (
              <tr key={p.prescriptionId}>
                <td>{p.medicationName} {p.dosage}</td>
                <td>{p.doctorName}</td>
                <td>{p.status}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Lab Results</h2>
        <table>
          <thead><tr><th>Test</th><th>Status</th><th>Result</th></tr></thead>
          <tbody>
            {labOrders.map((l) => (
              <tr key={l.labOrderId}>
                <td>{l.testName}</td>
                <td>{l.status}</td>
                <td>{l.resultText || "—"}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Vitals History</h2>
        <table>
          <thead><tr><th>HR</th><th>BP</th><th>Temp</th><th>SpO2</th><th>Recorded</th></tr></thead>
          <tbody>
            {vitals.map((v) => (
              <tr key={v.vitalId}>
                <td>{v.heartRate}</td>
                <td>{v.bloodPressure}</td>
                <td>{v.temperature}</td>
                <td>{v.oxygenSaturation}</td>
                <td>{new Date(v.recordedAt).toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </div>
  );
}
