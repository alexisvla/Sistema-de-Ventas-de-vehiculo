using Microsoft.EntityFrameworkCore;
using Sistema_Ventas_Vehiculos.DatabaseContext;
using Sistema_Ventas_Vehiculos.Dtos;
using Sistema_Ventas_Vehiculos.Models;

namespace Sistema_Ventas_Vehiculos.Repositories
{
    public class CustomerRepository
    {
        private readonly VentasDbContext _context;

        public CustomerRepository(VentasDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> ObtenerCustomer()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<CustomerDto?> ObtenerCustomerById(int id)
        {
            return await _context.Customers
                .Where(c => c.Id == id)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email,
                    Phone = c.Phone,
                    DocumentNumber = c.DocumentNumber,
                    CreatedAt = c.CreatedAt
                })
                .FirstOrDefaultAsync();
        }


        public async Task RegistarCustomer(CrearCustomerDto dto)
        {
            if (await _context.Customers.AnyAsync(c => c.Email == dto.Email))
                throw new Exception("El email ya está registrado.");

            if (await _context.Customers.AnyAsync(c => c.DocumentNumber == dto.DocumentNumber))
                throw new Exception("El documento ya está registrado.");

            var customer = new Customer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                DocumentNumber = dto.DocumentNumber,
                CreatedAt = DateTime.Now
            };

            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarCustomer(int id, ActualizarCustomerDto dto)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                throw new Exception("Cliente no encontrado.");

            customer.FullName = dto.FullName;
            customer.Phone = dto.Phone;

            await _context.SaveChangesAsync();
        }

        public async Task EliminarCustomer(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Sales)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                throw new Exception("Cliente no encontrado.");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}
