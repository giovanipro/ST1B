// Local sugerido: ST1B.Core.Interfaces.Data
using ST1B.Core.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ST1B.Core.Interfaces.Data
{
    public interface IPeopleRepository
    {
        // CRUD para People
        Task<People> GetByIdAsync(int id);
        Task<IEnumerable<People>> GetAllAsync();
        Task<People> AddAsync(People people);
        Task<People> UpdateAsync(People people);
        Task DeleteAsync(int id);

        // Operações específicas de Endereço (se o EF Core não gerenciar via Person.Addresses)
        // Ex:
        // Task AddAddressAsync(People_Address address);
        // Task DeleteAddressAsync(int addressId);
    }
}