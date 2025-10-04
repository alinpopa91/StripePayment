# StripePaymentAPI

**StripePaymentAPI** este o soluție modulară WebAPI dezvoltată în .NET 8, construită pe principiile **Clean Architecture**. Integrează Stripe pentru plăți unice și abonamente, oferind acces securizat la fișiere după plată, token-uri, facturare prin SmartBill și un sistem flexibil de utilizatori.

---

## 🎯 Funcționalități principale

- ✅ Plăți unice cu token-uri pentru acces la fișiere
- ✅ Abonamente săptămânale sau lunare, cu perioadă de probă opțională (7 zile cu 1 RON)
- ✅ Linkuri de descărcare securizate (SAS Token - Azure Blob)
- ✅ Integrare completă cu SmartBill pentru facturare
- ✅ Sistem de utilizatori cu roluri (inclusiv plăți fără autentificare)
- ✅ Jurnalizare activități în MongoDB
- ✅ Separare clară a responsabilităților prin Clean Architecture

---

## ⚙️ Configurare

Configurare prin `appsettings.json` sau variabile de mediu:

```json
{
  "Stripe": {
    "SecretKey": "sk_test_...",
    "WebhookSecret": "whsec_...",
    "SuccessUrl": "https://yourdomain.com/success",
    "CancelUrl": "https://yourdomain.com/cancel"
  },
  "MongoDB": {
    "ConnectionString": "...",
    "DatabaseName": "StripePaymentDB"
  },
  "BlobStorage": {
    "ConnectionString": "...",
    "ContainerName": "files"
  },
  "SmartBill": {
    "ApiKey": "...",
    "ClientCUI": "...",
    "CompanyName": "...",
    "Email": "..."
  },
  "AppSettings": {
    "GeneralSettings": {
      "ClientUrl": "http://localhost:5173"
    }
  }
}
```

MIT License © 2025 [HEXCLOUD CONSULTING](https://hexcloudai.com)