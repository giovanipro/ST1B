// Local sugerido: ST1B.Core.Interfaces.Services
using ST1B.UI.Modules.People.Items; // Dependência do ViewModel/UI Layer
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ST1B.Core.Interfaces.Services
{
    public interface IPeopleService
    {
        Task<IEnumerable<PeopleViewItem>> GetAllPeopleAsync();
        Task<PeopleViewItem> GetPeopleViewByIdAsync(int peopleId);
        Task<PeopleViewItem> SavePeopleAsync(PeopleViewItem people);
        Task DeletePeopleAsync(int peopleId);
        // Outras operações de negócio, como validações ou busca.
    }
}