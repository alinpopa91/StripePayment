# StripePaymentAPI

**StripePaymentAPI** is a modular WebAPI solution built with .NET 8, following **Clean Architecture** principles. It integrates Stripe for one-time and subscription payments, secure file access post-payment, token-based access, SmartBill invoicing, and a flexible user system.

---

## 🎯 Key Features

- ✅ One-time payments with token-based file access
- ✅ Weekly or monthly subscriptions with optional 7-day trials (1 RON)
- ✅ Secure download links via Azure Blob SAS Token
- ✅ Full SmartBill integration for invoicing
- ✅ Role-based user system (including guest payments)
- ✅ Activity logging in MongoDB
- ✅ Clean Architecture separation of concerns

---

## ⚙️ Configuration

Configuration via `appsettings.json` or environment variables:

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