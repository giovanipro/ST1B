using Microsoft.EntityFrameworkCore;
using ST1B.Core.Entities;
using ST1B.Core.Interfaces;
using System.Security;
using System.Threading.Tasks;

namespace ST1B.Infrastructure.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<string>> AuthenticateUserAsync(string username, SecureString password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.username == username);

            if (user == null)
                return new Result<string> { Sucess = false };

            string plainPassword = SecureStringToString(password);

            bool verified = BCrypt.Net.BCrypt.Verify(plainPassword, user.password_hash);

            return new Result<string>
            {
                Sucess = verified,
                Data = verified ? user.access_level : null
            };
        }

        public async Task<User> GetUserByNameAsync(string username)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.username == username);

            if (user == null) return null;

            return new User
            {
                user_id = user.user_id,
                username = user.username,
                password_hash = string.Empty // Nunca retorne a senha
            };
        }

        private string SecureStringToString(SecureString value)
        {
            if (value == null) return null;

            IntPtr ptr = System.Runtime.InteropServices.Marshal.SecureStringToBSTR(value);
            try
            {
                return System.Runtime.InteropServices.Marshal.PtrToStringBSTR(ptr);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ZeroFreeBSTR(ptr);
            }
        }
    }
}