namespace Sistema_Ventas_Vehiculos.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public int VehiculeId { get; set; }
        public int CustomerId { get; set; }
        public decimal SalePrice { get; set; }
        public DateTime SaleDate { get; set; }

        public Vehicle Vehicle { get; set; }
        public Customer Customer { get; set; }

    }
}
