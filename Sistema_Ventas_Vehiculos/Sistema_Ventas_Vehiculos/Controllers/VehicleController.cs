using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sistema_Ventas_Vehiculos.Dtos;
using Sistema_Ventas_Vehiculos.Models;
using Sistema_Ventas_Vehiculos.Repositories;

namespace Sistema_Ventas_Vehiculos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly VehicleRepository _repository;

        public VehicleController(VehicleRepository vehicleRepository)
        {
            _repository = vehicleRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetVehicles()
        {
            var vehicles = await _repository.ObtenerVehicles();
            return Ok(vehicles);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVehicle([FromBody] VehicleDto dto)
        {
            try
            {
                await _repository.RegistrarVehicles(dto);
                return Ok("Vehículo registrado correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVehicle(int id, [FromBody] ActualizarVehicleDto dto)
        {
            try
            {
                await _repository.EditarVehicle(id, dto);
                return Ok("Vehículo actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVehicleById(int id)
        {
            var vehicle = await _repository.ObtenerVehicleById(id);

            if (vehicle == null)
                return NotFound("Vehículo no encontrado.");

            return Ok(vehicle);
        }
    }
}
