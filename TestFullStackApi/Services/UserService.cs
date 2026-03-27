
using Microsoft.EntityFrameworkCore;
using TestFullStackApi.Data;
using TestFullStackApi.Models;

namespace TestFullStackApi.Services
{
    public class UserService:IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAll()
        {
            return await _context.Users
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<User> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                throw new Exception("Usuario no encontrado");

            return user;
        }

        public async Task<User> Create(User user)
        {
            // Validar email único
            var exists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == user.Email.ToLower());

            if (exists)
                throw new Exception("El correo ya está registrado");

            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User> Update(int id, User user)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
                throw new Exception("Usuario no encontrado");

            // Validar email único (excluyendo el actual)
            var exists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == user.Email.ToLower() && u.Id != id);

            if (exists)
                throw new Exception("El correo ya está registrado");

            // Actualizar campos
            existingUser.Name = user.Name;
            existingUser.BirthDate = user.BirthDate;
            existingUser.Profession = user.Profession;
            existingUser.Nationality = user.Nationality;
            existingUser.Phone = user.Phone;
            existingUser.Email = user.Email;
            existingUser.Salary = user.Salary;
            existingUser.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existingUser;
        }

        public async Task<bool> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
