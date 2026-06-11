namespace Lab12.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string? Name { get; set; }
        public float Price { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Detail>? Details { get; set; }
    }
}