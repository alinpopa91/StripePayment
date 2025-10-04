namespace StripePayment.Domain.Interfaces
{
    public interface IAppSettings
    {
        GeneralSettings GeneralSettings { get; set; }
        StripeSettings Stripe { get; set; }
        MongoSettings MongoDb { get; set; }
        JWT Jwt { get; set; }
        SmartBill SmartBill { get; set; }
        BlobStorage BlobStorage { get; set; }
        SmartBillSettings SmartBillSettings { get; set; }
    }

    public class GeneralSettings
    {
        public string ClientUrl { get; set; }
    }

    public class StripeSettings
    {
        public string SecretKey { get; set; }
        public string WebhookSecret { get; set; }
    }

    public class MongoSettings
    {
        public string ConnectionString { get; set; }
        public string Database { get; set; }
    }

    public class JWT
    {
        public string Key { get; set; }
    }

    public class SmartBill
    {
        public string Token { get; set; }
        public string Endpoint { get; set; }
        public string SeriesName { get; set; }
    }

    public class BlobStorage
    {
        public string ConnectionString { get; set; }
        public string ContainerName { get; set; }
    }

    public class SmartBillSettings
    {
        public string SmartBillApiToken { get; set; }
        public string SmartBillEmail { get; set; }
        public string SmartBillApiUrl { get; set; }
    }
}
