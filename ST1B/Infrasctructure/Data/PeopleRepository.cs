// Local sugerido: ST1B.Infrastructure.Data
using Microsoft.EntityFrameworkCore;
using ST1B.Core.Data.Entities;
using ST1B.Core.Interfaces.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ST1B.Infrastructure.Data
{
    public class PeopleRepository : IPeopleRepository
    {
        // 💡 Injeção do DbContext (Acesso aos DbSets)
        private readonly AppDbContext _context;

        public PeopleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<People> GetByIdAsync(int id)
        {
            return await _context.Peoples
                .Include(p => p.Addresses)
                .AsNoTracking() // 🛑 Adicionar AsNoTracking() aqui
                .FirstOrDefaultAsync(p => p.PeopleId == id);
        }

        public async Task<IEnumerable<People>> GetAllAsync()
        {
            // Lista todas as pessoas
            return await _context.Peoples
                .OrderBy(p => p.LegalName) // Ordenação para consistência
                .ToListAsync();
        }

        public async Task<People> AddAsync(People people)
        {
            // Define o controle de registro
            people.CreatedAt = DateTime.Now;
            people.UpdatedAt = null;

            // O EF Core deve gerenciar os endereços na coleção 'Addresses'
            await _context.Peoples.AddAsync(people);
            await _context.SaveChangesAsync();

            return people; // Retorna a entidade com o ID gerado pelo banco
        }

        // Local sugerido: ST1B.Infrastructure.Data
        public async Task<People> UpdateAsync(People people)
        {
            // ... (Seu código de desanexação e Attach/Modified para People)
            people.UpdatedAt = DateTime.Now;

            var entry = _context.Entry(people);
            if (entry.State != EntityState.Detached)
            {
                entry.State = EntityState.Detached;
            }
            _context.Peoples.Attach(people);
            entry.State = EntityState.Modified;

            // ... (Passo A: Remover endereços existentes no banco, sem AsNoTracking() aqui)
            var existingAddresses = await _context.PeopleAddresses
                .Where(pa => pa.PeopleId == people.PeopleId)
                .ToListAsync();

            _context.PeopleAddresses.RemoveRange(existingAddresses);

            // Passo B: Adicionar os novos endereços da entidade 'people'
            if (people.Addresses != null)
            {
                // 🛑 CORREÇÃO FINAL: Cria uma cópia da coleção antes de iterar e modificar!
                var addressesToInsert = people.Addresses.ToList();

                foreach (var address in addressesToInsert) // Use a cópia para a iteração
                {
                    // O desanexamento do objeto People já deveria ter desanexado os Addresses,
                    // mas repetimos a verificação de segurança aqui, com o Id=0
                    if (_context.Entry(address).State != EntityState.Detached)
                    {
                        _context.Entry(address).State = EntityState.Detached;
                    }

                    address.Id = 0; // Força o INSERT
                    address.PeopleId = people.PeopleId;
                }

                // Adiciona todos os objetos como novos.
                await _context.PeopleAddresses.AddRangeAsync(addressesToInsert); // Adiciona a cópia
            }

            // 3. Salvar as mudanças
            await _context.SaveChangesAsync();

            return people;
        }

        public async Task DeleteAsync(int id)
        {
            var people = await _context.Peoples.FindAsync(id);
            if (people != null)
            {
                _context.Peoples.Remove(people);
                // Devido ao .OnDelete(DeleteBehavior.Cascade) no DbContext, 
                // os endereços associados serão deletados automaticamente pelo banco.
                await _context.SaveChangesAsync();
            }
        }
    }
}