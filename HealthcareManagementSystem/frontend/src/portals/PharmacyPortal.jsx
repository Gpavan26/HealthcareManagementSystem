import { useEffect, useState } from "react";
import axiosClient from "../api/axiosClient";
import { useAuth } from "../context/AuthContext";
import { createClinicalConnection } from "../signalr/connection";

export default function PharmacyPortal() {
  const { user, logout } = useAuth();
  const [pending, setPending] = useState([]);
  const [inventory, setInventory] = useState([]);
  const [invForm, setInvForm] = useState({ medicationName: "", quantityOnHand: "", reorderLevel: "" });
  const [loadError, setLoadError] = useState("");

  const loadAll = async () => {
    try {
      const [p, i] = await Promise.all([
        axiosClient.get("/pharmacy/prescriptions/pending"),
        axiosClient.get("/pharmacy/inventory"),
      ]);
      setPending(p.data);
      setInventory(i.data);
      setLoadError("");
    } catch {
      //setLoadError("Could not load live data (backend not connected). You're viewing the portal layout only.");
    }
  };

  useEffect(() => {
    loadAll();
    let connection;
    try {
      connection = createClinicalConnection();
      connection.on("NewPrescription", loadAll);
      connection.start().then(() => connection.invoke("JoinGroup", "Pharmacy")).catch(() => {});
    } catch { /* ignore */ }
    return () => connection?.stop();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const fulfill = async (id) => {
    try {
      await axiosClient.put(`/pharmacy/prescriptions/${id}/fulfill`);
      loadAll();
    } catch {
      setLoadError("Could not submit - backend not connected.");
    }
  };

  const upsertInventory = async (e) => {
    e.preventDefault();
    try {
      await axiosClient.post("/pharmacy/inventory", {
        medicationName: invForm.medicationName,
        quantityOnHand: Number(invForm.quantityOnHand),
        reorderLevel: Number(invForm.reorderLevel),
      });
      setInvForm({ medicationName: "", quantityOnHand: "", reorderLevel: "" });
      loadAll();
    } catch {
      setLoadError("Could not submit - backend not connected.");
    }
  };

  return (
    <div className="portal">
      <header>
        <h1>Pharmacy Portal — {user.fullName}</h1>
        <button onClick={logout}>Log Out</button>
      </header>

      {loadError && <p className="error" style={{ marginBottom: "1rem" }}>{loadError}</p>}

      <section>
        <h2>Pending Prescriptions</h2>
        <table>
          <thead><tr><th>Patient</th><th>Doctor</th><th>Medication</th><th></th></tr></thead>
          <tbody>
            {pending.map((p) => (
              <tr key={p.prescriptionId}>
                <td>{p.patientName}</td>
                <td>{p.doctorName}</td>
                <td>{p.medicationName} {p.dosage}</td>
                <td><button onClick={() => fulfill(p.prescriptionId)}>Fulfill</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section>
        <h2>Inventory</h2>
        <form onSubmit={upsertInventory}>
          <input placeholder="Medication" value={invForm.medicationName} onChange={(e) => setInvForm({ ...invForm, medicationName: e.target.value })} required />
          <input placeholder="Quantity" value={invForm.quantityOnHand} onChange={(e) => setInvForm({ ...invForm, quantityOnHand: e.target.value })} required />
          <input placeholder="Reorder Level" value={invForm.reorderLevel} onChange={(e) => setInvForm({ ...invForm, reorderLevel: e.target.value })} required />
          <button type="submit">Save</button>
        </form>
        <table>
          <thead><tr><th>Medication</th><th>Qty</th><th>Reorder Level</th></tr></thead>
          <tbody>
            {inventory.map((i) => (
              <tr key={i.inventoryItemId} className={i.quantityOnHand <= i.reorderLevel ? "low-stock" : ""}>
                <td>{i.medicationName}</td>
                <td>{i.quantityOnHand}</td>
                <td>{i.reorderLevel}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </div>
  );
}
