import { useEffect, useState } from 'react';
import {
  getSubscription,
  getInvoices,
  getOneTimePayments,
  getAllPlans,
  createOneTimePayment,
  subscribeToPlan,
  cancelSubscription,
} from '../api';
import 'bootstrap/dist/css/bootstrap.min.css';
import './Dashboard.css';

export default function Dashboard() {
  const [subscription, setSubscription] = useState(null);
  const [invoices, setInvoices] = useState([]);
  const [payments, setPayments] = useState([]);
  const [plans, setPlans] = useState([]);
  const [loading, setLoading] = useState(true);
  const [tokenAmount, setTokenAmount] = useState(10);

  useEffect(() => {
    async function fetchData() {
      try {
        const [subRes, invRes, payRes, plansRes] = await Promise.all([
          getSubscription(),
          getInvoices(),
          getOneTimePayments(),
          getAllPlans(),
        ]);

        debugger;
        if (subRes.data.status == 'active') {
          setSubscription(subRes.data);
        }
        setInvoices(invRes.data);
        setPayments(payRes.data);
        setPlans(plansRes.data);
      } catch (err) {
        console.error('Eroare la încărcare:', err);
      } finally {
        setLoading(false);
      }
    }
    fetchData();
  }, []);

  const handlePay = async () => {
    try {
      const res = await createOneTimePayment({
        amount: tokenAmount,
        currency: 'ron',
        tokens: tokenAmount,
      });
      window.location.href = res.data.url;
    } catch (err) {
      alert('Eroare la plată.');
      console.error(err);
    }
  };

  const handleSubscribe = async (priceId) => {
    try {
      const res = await subscribeToPlan(priceId);
      window.location.href = res.data.url;
    } catch (err) {
      alert('Eroare la abonare.');
      console.error(err);
    }
  };

  const handleCancel = async () => {
    try {
      const res = await cancelSubscription();
      alert(res.data.message);
      setSubscription(null);
    } catch (err) {
      alert('Eroare la anulare abonament.');
      console.error(err);
    }
  };

  const handleLogout = () => {
    localStorage.removeItem('token');
    window.location.href = '/';
  };

  if (loading) return <p>Se încarcă...</p>;

  const renderInvoiceDetails = (inv) => (
    <tr key={inv.id}>
      <td>{inv.number || inv.id}</td>
      <td>{inv.customer_name || 'Fără nume'}</td>
      <td>{inv.currency?.toUpperCase()}</td>
      <td>
        {Number(inv.amountPaid || inv.total || inv.amount_received) / 100} RON
      </td>
      <td>{inv.status || 'succeeded'}</td>
      <td>
        {inv.created
          ? new Date(inv.created * 1000 || inv.created).toLocaleDateString()
          : '—'}
      </td>
      <td>
        {inv.invoice_pdf ? (
          <a href={inv.invoice_pdf} target="_blank" rel="noreferrer">
            PDF
          </a>
        ) : (
          '—'
        )}
      </td>
    </tr>
  );

  return (
    <div className="container mt-4">
      <div className="d-flex justify-content-between align-items-center mb-3">
        <h2>💳 Dashboard Plăți & Abonamente</h2>
        <button className="btn btn-danger" onClick={handleLogout}>
          Logout
        </button>
      </div>

      <div className="my-3 d-flex align-items-center gap-3">
        <input
          type="number"
          min={1}
          value={tokenAmount}
          onChange={(e) => setTokenAmount(Number(e.target.value))}
          className="form-control w-auto"
        />
        <button className="btn btn-primary" onClick={handlePay}>
          Cumpără {tokenAmount} tokeni ({tokenAmount} RON)
        </button>
      </div>

      <div className="mb-4">
        {!subscription ? (
          <>
            <h4>Selectează un plan:</h4>
            <ul className="list-group">
              {plans
                .sort((a, b) => a.displayOrder - b.displayOrder)
                .map((plan) => (
                  <li
                    key={plan.priceId}
                    className="list-group-item d-flex justify-content-between align-items-center"
                  >
                    <span>{plan.name}</span>
                    <button
                      className="btn btn-success"
                      onClick={() => handleSubscribe(plan.priceId)}
                    >
                      Abonează-te
                    </button>
                  </li>
                ))}
            </ul>
          </>
        ) : (
          <div className="p-3 bg-light border rounded">
            <h4>📅 Abonament activ</h4>
            <p>
              <strong>Status:</strong> {subscription.status}
            </p>
            <p>
              <strong>Început:</strong>{' '}
              {new Date(subscription.start_date * 1000).toLocaleDateString()}
            </p>
            <p>
              <strong>Plan Stripe:</strong>{' '}
              {subscription.items?.data?.[0]?.price?.nickname || '-'}
            </p>
            <button className="btn btn-warning" onClick={handleCancel}>
              Anulează abonamentul
            </button>
          </div>
        )}
      </div>

      <h3>🧾 Plăți one-time (tokeni)</h3>
      <div className="table-responsive">
        <table className="table table-striped">
          <thead>
            <tr>
              <th>ID</th>
              <th>Client</th>
              <th>Suma</th>
              <th>Monedă</th>
              <th>Tokeni</th>
              <th>Status</th>
              <th>Data</th>
              <th>PDF</th>
            </tr>
          </thead>
          <tbody>
            {payments
              .filter((pmt) => pmt.status === 'succeeded')
              .map((pmt) => (
                <tr key={pmt.id}>
                  <td>{pmt.id}</td>
                  <td>{pmt.customer || '-'}</td>
                  <td>{pmt.amount || '<0'}</td>
                  <td>{pmt.currency?.toUpperCase()}</td>
                  <td>{pmt.metadata.tokens}</td>
                  <td>{pmt.status}</td>
                  <td>
                    {pmt.created
                      ? new Date(pmt.created * 1000).toLocaleDateString()
                      : '—'}
                  </td>
                  <td>—</td>
                </tr>
              ))}
          </tbody>
        </table>
      </div>

      <h3>📄 Plăți din abonamente</h3>
      <div className="table-responsive">
        <table className="table table-striped">
          <thead>
            <tr>
              <th>ID</th>
              <th>Client</th>
              <th>Monedă</th>
              <th>Suma</th>
              <th>Status</th>
              <th>Data</th>
              <th>PDF</th>
            </tr>
          </thead>
          <tbody>{invoices.map(renderInvoiceDetails)}</tbody>
        </table>
      </div>
    </div>
  );
}
