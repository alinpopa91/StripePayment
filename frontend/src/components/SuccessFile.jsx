import { useEffect, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { verifyFileDownload } from "../api";
import "bootstrap/dist/css/bootstrap.min.css";

export default function SuccessFile() {
  const [searchParams] = useSearchParams();
  const sessionId = searchParams.get("session_id");

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [downloadUrl, setDownloadUrl] = useState(null);
  const [fileName, setFileName] = useState(null);

  useEffect(() => {
    async function verify() {
      if (!sessionId) {
        setError("Lipsă session ID.");
        setLoading(false);
        return;
      }

      try {
        const response = await verifyFileDownload(sessionId);

        const file = window.URL.createObjectURL(new Blob([response.data]));
        const contentDisposition = response.headers["content-disposition"];

        let name = "fisier.pdf";
        if (contentDisposition) {
          const match = contentDisposition.match(/filename=?"?([^";]+)"?/);
          if (match && match[1]) {
            name = decodeURIComponent(match[1]);
          }
        }

        setDownloadUrl(file);
        setFileName(name);
      } catch (err) {
        console.error(err);
        setError("Plata a eșuat sau fișierul nu poate fi descărcat.");
      } finally {
        setLoading(false);
      }
    }

    verify();
  }, [sessionId]);

  const handleDownload = () => {
    if (!downloadUrl || !fileName) return;

    const a = document.createElement("a");
    a.href = downloadUrl;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
  };

  return (
    <div className="container mt-5">
      <h2>✅ Confirmare plată</h2>
      {loading && <p>Se verifică sesiunea de plată...</p>}
      {error && <div className="alert alert-danger">{error}</div>}
      {!loading && !error && (
        <div className="text-center">
          <p>
            Plata a fost efectuată cu succes. Fișierul este pregătit pentru
            descărcare.
          </p>
          <button className="btn btn-success" onClick={handleDownload}>
            Descarcă fișierul
          </button>
        </div>
      )}
    </div>
  );
}
