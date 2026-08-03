using Microsoft.EntityFrameworkCore;
using ParkingManagement.Data;
using ParkingManagement.DTO;
using ParkingManagement.Models;

namespace ParkingManagement.Services
{
    public class UserService
    {
        private readonly ParkingDbContext _parkingDbContext;
        public UserService(ParkingDbContext parkingDbContext)
        {
            _parkingDbContext=parkingDbContext;
        }

        public async Task<bool> Register(UserRegisterDTO registerDTO) 
        {
            if (await _parkingDbContext.Users.AnyAsync(x => x.Email == registerDTO.Email))
                return false;

            User user = new User
            {
                Name = registerDTO.Name,
                Email = registerDTO.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDTO.Password)
            };

            _parkingDbContext.Users.Add(user);
            await _parkingDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<User?> Login(UserLoginDTO userLoginDTO) 
        {
            var user = await _parkingDbContext.Users
                    .FirstOrDefaultAsync(x => x.Email == userLoginDTO.Email);

            if (user == null)
                return null;

            bool ok = BCrypt.Net.BCrypt.Verify(
                    userLoginDTO.Password,
                    user.PasswordHash
                    );

            return ok ? user : null;
        }
    }
}
