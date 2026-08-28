import { useEffect, useState } from "react";
import axiosClient from "../api/axiosClient";
import { useAuth } from "../context/AuthContext";
import { createClinicalConnection } from "../signalr/connection";

export default function DoctorPortal() {
  const { user, logout } = useAuth();
  const [appointments, setAppointments] = useState([]);
  const [prescriptions, setPrescriptions] = useState([]);
  const [labOrders, setLabOrders] = useState([]);
  const [rxForm, setRxForm] = useState({ patientId: "", medicationName: "", dosage: "", instructions: "" });
  const [labForm, setLabForm] = useState({ patientId: "", testName: "" });
  const [loadError, setLoadError] = useState("");

  const loadAll = async () => {
    try {
      const [a, p, l] = await Promise.all([
        axiosClient.get("/doctor/appointments"),
        axiosClient.get("/doctor/prescriptions"),
        axiosClient.get("/doctor/lab-orders"),
      ]);
      setAppointments(a.data);
      setPrescriptions(p.data);
      setLabOrders(l.data);
      setLoadError("");
    } catch {
      // No working backend / not really authenticated - show the UI anyway with empty data.
     // setLoadError("Could not load live data (backend not connected). You're viewing the portal layout only.");
    }
  };

  useEffect(() => {
    loadAll();
    let connection;
    try {
      connection = createClinicalConnection();
      connection.on("NewAppointment", loadAll);
      connection.on("PrescriptionFulfilled", loadAll);
      connection.start().then(() => connection.invoke("JoinGroup", `Doctor-${user.userId}`)).catch(() => {});
    } catch { /* ignore if SignalR can't connect */ }
    return () => connection?.stop();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const createPrescription = async (e) => {
    e.preventDefault();
    try {
      await axiosClient.post("/doctor/prescriptions", {
        patientId: Number(rxForm.patientId),
        medicationName: rxForm.medicationName,
        dosage: rxForm.dosage,
        instructions: rxForm.instructions,
      });
      setRxForm({ patientId: "", medicationName: "", dosage: "", instructions: "" });
      loadAll();
    } catch {
      setLoadError("Could not submit - backend not connected.");
    }
  };

  const createLabOrder = async (e) => {
    e.preventDefault();
    try {
      await axiosClient.post("/doctor/lab-orders", { patientId: Number(labForm.patientId), testName: labForm.testName });
      setLabForm({ patientId: "", testName: "" });
      loadAll();
    } catch {
      setLoadError("Could not submit - backend not connected.");
    }
  };

  return (
    <div className="portal">
      <header>
        <h1>Doctor Portal — {user.fullName}</h1>
        <button onClick={logout}>Log Out</button>
      </header>

      {loadError && <p className="error" style={{ marginBottom: "1rem" }}>{loadError}</p>}

      <section>
        <h2>Appointments</h2>
        <table>
          <thead><tr><th>Patient</th><th>Date</th><th>Status</th><th>Reason</th></tr></thead>
          <tbody>
            {appointments.map((a) => (
              <tr key={a.appointmentId}>
                <td>{a.patientName}</td>
                <td>{new Date(a.appointmentDate).toLocaleString()}</td>
                <td>{a.status}</td>
                <td>{a.reason}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Write e-Prescription</h2>
        <form onSubmit={createPrescription}>
          <input placeholder="Patient ID" value={rxForm.patientId} onChange={(e) => setRxForm({ ...rxForm, patientId: e.target.value })} required />
          <input placeholder="Medication" value={rxForm.medicationName} onChange={(e) => setRxForm({ ...rxForm, medicationName: e.target.value })} required />
          <input placeholder="Dosage" value={rxForm.dosage} onChange={(e) => setRxForm({ ...rxForm, dosage: e.target.value })} />
          <input placeholder="Instructions" value={rxForm.instructions} onChange={(e) => setRxForm({ ...rxForm, instructions: e.target.value })} />
          <button type="submit">Send to Pharmacy</button>
        </form>
        <table>
          <thead><tr><th>Patient</th><th>Medication</th><th>Status</th></tr></thead>
          <tbody>
            {prescriptions.map((p) => (
              <tr key={p.prescriptionId}>
                <td>{p.patientName}</td>
                <td>{p.medicationName} {p.dosage}</td>
                <td>{p.status}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Order Lab Test</h2>
        <form onSubmit={createLabOrder}>
          <input placeholder="Patient ID" value={labForm.patientId} onChange={(e) => setLabForm({ ...labForm, patientId: e.target.value })} required />
          <input placeholder="Test Name" value={labForm.testName} onChange={(e) => setLabForm({ ...labForm, testName: e.target.value })} required />
          <button type="submit">Order Test</button>
        </form>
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
    </div>
  );
}
