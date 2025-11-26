using ST1B.Core.Entities;
using System.Security;
using System.Threading.Tasks;

namespace ST1B.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<Result<string>> AuthenticateUserAsync(string username, SecureString password);
        Task<User> GetUserByNameAsync(string username);
    }
}