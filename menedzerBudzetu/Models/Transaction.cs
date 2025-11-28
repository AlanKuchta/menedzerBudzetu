namespace menedzerBudzetu.Models
{
    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
    }
}
