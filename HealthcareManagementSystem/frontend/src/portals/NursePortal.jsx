import { useState, useEffect } from "react";
import axiosClient from "../api/axiosClient";
import { useAuth } from "../context/AuthContext";
import { createClinicalConnection } from "../signalr/connection";

export default function NursePortal() {
  const { user, logout } = useAuth();
  const [vitalForm, setVitalForm] = useState({ patientId: "", heartRate: "", bloodPressure: "", temperature: "", oxygenSaturation: "" });
  const [labForm, setLabForm] = useState({ labOrderId: "", resultText: "" });
  const [lookupPatientId, setLookupPatientId] = useState("");
  const [vitalsForPatient, setVitalsForPatient] = useState([]);
  const [alert, setAlert] = useState(null);
  const [message, setMessage] = useState("");
  const [loadError, setLoadError] = useState("");

  useEffect(() => {
    let connection;
    try {
      connection = createClinicalConnection();
      connection.on("VitalAlert", (data) => setAlert(data));
      connection.start().then(() => connection.invoke("JoinGroup", "Doctor-Alerts")).catch(() => {});
    } catch { /* ignore */ }
    return () => connection?.stop();
  }, []);

  const recordVitals = async (e) => {
    e.preventDefault();
    try {
      await axiosClient.post("/nurse/vitals", {
        patientId: Number(vitalForm.patientId),
        heartRate: Number(vitalForm.heartRate),
        bloodPressure: vitalForm.bloodPressure,
        temperature: Number(vitalForm.temperature),
        oxygenSaturation: Number(vitalForm.oxygenSaturation),
      });
      setMessage("Vitals recorded.");
      setLoadError("");
      setVitalForm({ patientId: "", heartRate: "", bloodPressure: "", temperature: "", oxygenSaturation: "" });
    } catch {
      setLoadError("Could not submit - backend not connected.");
    }
  };

  const submitLabResult = async (e) => {
    e.preventDefault();
    try {
      await axiosClient.put(`/nurse/lab-orders/${labForm.labOrderId}/result`, { resultText: labForm.resultText });
      setMessage("Lab result submitted.");
      setLoadError("");
      setLabForm({ labOrderId: "", resultText: "" });
    } catch {
      setLoadError("Could not submit - backend not connected.");
    }
  };

  const lookupVitals = async (e) => {
    e.preventDefault();
    try {
      const { data } = await axiosClient.get(`/nurse/vitals/${lookupPatientId}`);
      setVitalsForPatient(data);
      setLoadError("");
    } catch {
     // setLoadError("Could not load data - backend not connected.");
    }
  };

  return (
    <div className="portal">
      <header>
        <h1>Nurse Portal — {user.fullName}</h1>
        <button onClick={logout}>Log Out</button>
      </header>

      {loadError && <p className="error" style={{ marginBottom: "1rem" }}>{loadError}</p>}
      {alert && <div className="alert">⚠ Vital alert — Patient {alert.patientId}: HR {alert.heartRate}, SpO2 {alert.oxygenSaturation}</div>}
      {message && <p className="success">{message}</p>}

      <section>
        <h2>Record Vitals</h2>
        <form onSubmit={recordVitals}>
          <input placeholder="Patient ID" value={vitalForm.patientId} onChange={(e) => setVitalForm({ ...vitalForm, patientId: e.target.value })} required />
          <input placeholder="Heart Rate" value={vitalForm.heartRate} onChange={(e) => setVitalForm({ ...vitalForm, heartRate: e.target.value })} required />
          <input placeholder="Blood Pressure (e.g. 120/80)" value={vitalForm.bloodPressure} onChange={(e) => setVitalForm({ ...vitalForm, bloodPressure: e.target.value })} />
          <input placeholder="Temperature" value={vitalForm.temperature} onChange={(e) => setVitalForm({ ...vitalForm, temperature: e.target.value })} required />
          <input placeholder="SpO2" value={vitalForm.oxygenSaturation} onChange={(e) => setVitalForm({ ...vitalForm, oxygenSaturation: e.target.value })} required />
          <button type="submit">Record</button>
        </form>
      </section>

      <section>
        <h2>Look Up Patient Vitals</h2>
        <form onSubmit={lookupVitals}>
          <input placeholder="Patient ID" value={lookupPatientId} onChange={(e) => setLookupPatientId(e.target.value)} required />
          <button type="submit">Look Up</button>
        </form>
        <table>
          <thead><tr><th>HR</th><th>BP</th><th>Temp</th><th>SpO2</th><th>Recorded</th></tr></thead>
          <tbody>
            {vitalsForPatient.map((v) => (
              <tr key={v.vitalId}>
                <td>{v.heartRate}</td><td>{v.bloodPressure}</td><td>{v.temperature}</td><td>{v.oxygenSaturation}</td>
                <td>{new Date(v.recordedAt).toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Submit Lab Result</h2>
        <form onSubmit={submitLabResult}>
          <input placeholder="Lab Order ID" value={labForm.labOrderId} onChange={(e) => setLabForm({ ...labForm, labOrderId: e.target.value })} required />
          <textarea placeholder="Result" value={labForm.resultText} onChange={(e) => setLabForm({ ...labForm, resultText: e.target.value })} required />
          <button type="submit">Submit</button>
        </form>
      </section>
    </div>
  );
}
