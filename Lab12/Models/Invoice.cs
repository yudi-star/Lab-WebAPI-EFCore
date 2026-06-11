namespace Lab12.Models
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public int CustomerID { get; set; }
        public DateTime Date { get; set; }
        public string? InvoiceNumber { get; set; }
        public float Total { get; set; }
        public bool IsActive { get; set; } = true;
        public Customer? Customer { get; set; }
        public ICollection<Detail>? Details { get; set; }
    }
}