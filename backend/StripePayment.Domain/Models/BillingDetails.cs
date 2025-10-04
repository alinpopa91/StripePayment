namespace StripePaymentAPI.Models
{
    public class BillingDetails
    {
        public string Name { get; set; }           // Nume persoană sau firmă
        public string Email { get; set; }          // Email pentru factură
        public string Address { get; set; }        // Adresă completă
        public string CUI { get; set; }            // Cod fiscal (dacă e firmă)
        public bool IsCompany => !string.IsNullOrWhiteSpace(CUI);
    }

}
