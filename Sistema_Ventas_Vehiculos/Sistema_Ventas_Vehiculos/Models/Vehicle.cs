namespace Sistema_Ventas_Vehiculos.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string VIN { get; set; } = null!;
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
        public Sale sale { get; set; }
    }
}
