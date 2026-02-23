using Microsoft.EntityFrameworkCore;
using Sistema_Ventas_Vehiculos.DatabaseContext;
using Sistema_Ventas_Vehiculos.Dtos;
using Sistema_Ventas_Vehiculos.Models;

namespace Sistema_Ventas_Vehiculos.Repositories
{
    public class VehicleRepository
    {
        private readonly VentasDbContext _context;
        public VehicleRepository(VentasDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Vehicle>> ObtenerVehicles()
        {
            return await _context.Vehicles.ToListAsync();
        } 

        public async Task RegistrarVehicles(VehicleDto Dto)
        {
            if (Dto.Price < 0)
                throw new Exception("El precio no puede ser negativo.");

            if (Dto.Year > DateTime.Now.Year)
                throw new Exception("El año no puede ser mayor al año actual.");

            var vinExists = await _context.Vehicles
                .AnyAsync(v => v.VIN == Dto.VIN);

            if (vinExists)
                throw new Exception("El VIN ya existe.");

            var vehicle = new Vehicle
            {
                Brand = Dto.Brand,
                Model = Dto.Model,
                Year = Dto.Year,
                Price = Dto.Price,
                VIN = Dto.VIN,
                IsAvailable = true,
                CreatedAt = DateTime.Now
            };

            await _context.Vehicles.AddAsync(vehicle);
            await _context.SaveChangesAsync();
        }

        public async Task EditarVehicle(int id, ActualizarVehicleDto dto)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);

            if (vehicle == null)
                throw new Exception("Vehículo no encontrado.");

            // Validaciones
            if (dto.Price < 0)
                throw new Exception("El precio no puede ser negativo.");

            if (dto.Year > DateTime.Now.Year)
                throw new Exception("El año no puede ser mayor al actual.");

            vehicle.Brand = dto.Brand;
            vehicle.Model = dto.Model;
            vehicle.Year = dto.Year;
            vehicle.Price = dto.Price;
            vehicle.IsAvailable = dto.IsAvailable;

            await _context.SaveChangesAsync();
        }

        public async Task<Vehicle?> ObtenerVehicleById(int id)
        {
            return await _context.Vehicles
                .FirstOrDefaultAsync(v => v.Id == id);
        }
    }
}
