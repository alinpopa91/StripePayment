using StripePayment.Domain.Interfaces;

namespace StripePayment.Domain.Models
{

    public class AppSettings : IAppSettings
    {
        public GeneralSettings GeneralSettings { get; set; }
        public StripeSettings Stripe { get; set; }
        public MongoSettings MongoDb { get; set; }
        public JWT Jwt { get; set; }
        public SmartBill SmartBill { get; set; }
        public BlobStorage BlobStorage { get; set; }
        public SmartBillSettings SmartBillSettings { get; set; }

    }


}
