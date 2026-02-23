namespace Sistema_Ventas_Vehiculos.Dtos
{
    public class VehicleDto
    {
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string VIN { get; set; } = null!;
    }
}
