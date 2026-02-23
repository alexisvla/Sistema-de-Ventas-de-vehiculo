namespace Sistema_Ventas_Vehiculos.Dtos
{
    public class ActualizarVehicleDto
    {
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
    }
}
