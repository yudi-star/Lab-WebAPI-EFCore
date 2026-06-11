namespace Lab12.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DocumentNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Invoice>? Invoices { get; set; }
    }
}