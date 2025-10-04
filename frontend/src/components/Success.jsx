import { useEffect, useState } from "react";
import { verifyStripeSession } from "../api";
import "bootstrap/dist/css/bootstrap.min.css";

export default function Success() {
  const [status, setStatus] = useState("loading");
  const [details, setDetails] = useState(null);

  useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    const sessionId = params.get("session_id");

    if (sessionId) {
      verifyStripeSession(sessionId)
        .then((res) => {
          setDetails(res.data);
          setStatus("success");
        })
        .catch((err) => {
          console.error("Eroare la verificare sesiune:", err);
          setStatus("error");
        });
    } else {
      setStatus("no-session");
    }
  }, []);

  return (
    <div className="container mt-5">
      {status === "loading" && <p>🔄 Se verifică plata...</p>}

      {status === "success" && (
        <div className="alert alert-success">
          <h2>✅ Plata a fost procesată cu succes!</h2>
          <p>Mulțumim pentru achiziție.</p>
          {details && (
            <div className="mt-3">
              <h5>Detalii tranzacție:</h5>
              <ul>
                <li>
                  <strong>Stripe Session:</strong> {details.sessionId}
                </li>
                <li>
                  <strong>Sumă:</strong> {details.amount / 100}{" "}
                  {details.currency?.toUpperCase()}
                </li>
                <li>
                  <strong>Status:</strong> {details.status}
                </li>
                <li>
                  <strong>Tip:</strong> {details.type}
                </li>
              </ul>
            </div>
          )}
        </div>
      )}

      {status === "error" && (
        <div className="alert alert-danger">
          ❌ Eroare la verificarea plății. Te rugăm să contactezi suportul.
        </div>
      )}

      {status === "no-session" && (
        <div className="alert alert-warning">
          ⚠️ Nu s-a putut găsi sesiunea de plată. Verifică URL-ul.
        </div>
      )}
    </div>
  );
}
