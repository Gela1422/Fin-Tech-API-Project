namespace FinTechAPI.Models
{
    public class Transaction
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public Guid Id { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
