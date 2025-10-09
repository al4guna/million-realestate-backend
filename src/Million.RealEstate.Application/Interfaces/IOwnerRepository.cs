using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Million.RealEstate.Domain.Entities;

namespace Million.RealEstate.Application.Interfaces
{
    public interface IOwnerRepository
    {
        Task<IEnumerable<Owner>> GetAllAsync();
        Task<Owner?> GetByIdAsync(Guid id);
        Task AddAsync(Owner owner);
        Task UpdateAsync(Owner owner);
        Task DeleteAsync(Guid id);
    }
}
