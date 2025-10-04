import { useState } from "react";
import { register } from "../api";
import { useNavigate } from "react-router-dom";
import "bootstrap/dist/css/bootstrap.min.css";

export default function Register() {
  const navigate = useNavigate();
  const [form, setForm] = useState({
    email: "",
    name: "",
    phone: "",
    billingName: "",
    billingEmail: "",
    billingAddress: "",
    billingCUI: "",
  });
  const [error, setError] = useState("");
  const [success, setSuccess] = useState(false);

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    setSuccess(false);
    try {
      await register({
        email: form.email,
        name: form.name,
        phone: form.phone,
        roles: ["user"],
        stripeCustomerId: "",
        stripeSubscriptionId: "",
        stripePriceId: "",
        billingDetails: {
          name: form.billingName,
          email: form.billingEmail,
          address: form.billingAddress,
          cui: form.billingCUI,
        },
      });
      setSuccess(true);
      setTimeout(() => navigate("/login"), 2000);
    } catch (err) {
      setError("Eroare la înregistrare. Verifică datele completate.");
      console.error(err);
    }
  };

  return (
    <div className="container mt-5" style={{ maxWidth: 600 }}>
      <h2>📝 Înregistrare</h2>
      <form onSubmit={handleSubmit} className="mt-4">
        <div className="mb-3">
          <label className="form-label">Email</label>
          <input
            type="email"
            name="email"
            className="form-control"
            value={form.email}
            onChange={handleChange}
            required
          />
        </div>
        <div className="mb-3">
          <label className="form-label">Nume</label>
          <input
            type="text"
            name="name"
            className="form-control"
            value={form.name}
            onChange={handleChange}
            required
          />
        </div>
        <div className="mb-3">
          <label className="form-label">Telefon</label>
          <input
            type="text"
            name="phone"
            className="form-control"
            value={form.phone}
            onChange={handleChange}
            required
          />
        </div>

        <h5 className="mt-4">📄 Detalii facturare</h5>
        <div className="mb-3">
          <label className="form-label">Nume (persoană sau firmă)</label>
          <input
            type="text"
            name="billingName"
            className="form-control"
            value={form.billingName}
            onChange={handleChange}
            required
          />
        </div>
        <div className="mb-3">
          <label className="form-label">Email pentru factură</label>
          <input
            type="email"
            name="billingEmail"
            className="form-control"
            value={form.billingEmail}
            onChange={handleChange}
            required
          />
        </div>
        <div className="mb-3">
          <label className="form-label">Adresă completă</label>
          <input
            type="text"
            name="billingAddress"
            className="form-control"
            value={form.billingAddress}
            onChange={handleChange}
            required
          />
        </div>
        <div className="mb-3">
          <label className="form-label">Cod fiscal (CUI)</label>
          <input
            type="text"
            name="billingCUI"
            className="form-control"
            value={form.billingCUI}
            onChange={handleChange}
          />
        </div>

        {error && <div className="alert alert-danger">{error}</div>}
        {success && (
          <div className="alert alert-success">
            Contul a fost creat. Vei fi redirecționat...
          </div>
        )}

        <button type="submit" className="btn btn-primary w-100">
          Creează cont
        </button>
      </form>
    </div>
  );
}
