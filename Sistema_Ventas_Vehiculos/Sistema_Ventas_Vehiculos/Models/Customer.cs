namespace Sistema_Ventas_Vehiculos.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string DocumentNumber { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public ICollection<Sale> Sales { get; set; }
    }
}
