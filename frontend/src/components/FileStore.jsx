import { useEffect, useState } from "react";
import { listAvailableFiles, purchaseFile } from "../api";
import "bootstrap/dist/css/bootstrap.min.css";

export default function FileStore() {
  const [files, setFiles] = useState([]);
  const [loading, setLoading] = useState(true);
  const [purchasingFileId, setPurchasingFileId] = useState(null);

  useEffect(() => {
    async function fetchFiles() {
      try {
        const res = await listAvailableFiles();
        setFiles(res.data);
      } catch (err) {
        console.error("Eroare la încărcarea fișierelor:", err);
      } finally {
        setLoading(false);
      }
    }

    fetchFiles();
  }, []);

  const handlePurchase = async (fileId) => {
    try {
      setPurchasingFileId(fileId);
      const res = await purchaseFile(fileId);
      window.location.href = res.data.url;
    } catch (err) {
      alert("Eroare la inițierea plății.");
      console.error(err);
    } finally {
      setPurchasingFileId(null);
    }
  };

  if (loading) return <p>Se încarcă lista de fișiere...</p>;

  return (
    <div className="container mt-4">
      <h2>📁 Fișiere disponibile pentru descărcare</h2>
      <div className="table-responsive mt-3">
        <table className="table table-bordered table-hover">
          <thead>
            <tr>
              <th>Nume</th>
              <th>Preț (RON)</th>
              <th>Acțiune</th>
            </tr>
          </thead>
          <tbody>
            {files.map((file) => (
              <tr key={file.documentId}>
                <td>{file.fileName}</td>
                <td>{file.price.toFixed(2)} RON</td>
                <td>
                  <button
                    className="btn btn-primary"
                    disabled={purchasingFileId === file.documentId}
                    onClick={() => handlePurchase(file.documentId)}
                  >
                    {purchasingFileId === file.documentId
                      ? "Se procesează..."
                      : "Cumpără și descarcă"}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
