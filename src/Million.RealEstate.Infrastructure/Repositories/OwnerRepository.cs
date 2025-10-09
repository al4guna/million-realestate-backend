using Million.RealEstate.Application.Interfaces;
using Million.RealEstate.Domain.Entities;
using Million.RealEstate.Infrastructure.Persistence;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Million.RealEstate.Infrastructure.Repositories
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly MongoDbContext _context;

        public OwnerRepository(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Owner>> GetAllAsync()
        {
            return await _context.Owners.Find(FilterDefinition<Owner>.Empty).ToListAsync();
        }

        public async Task<Owner?> GetByIdAsync(Guid id)
        {
            return await _context.Owners.Find(o => o.IdOwner == id).FirstOrDefaultAsync();
        }

        public async Task AddAsync(Owner owner)
        {
            await _context.Owners.InsertOneAsync(owner);
        }

        public async Task UpdateAsync(Owner owner)
        {
            var filter = Builders<Owner>.Filter.Eq(o => o.IdOwner, owner.IdOwner);
            await _context.Owners.ReplaceOneAsync(filter, owner);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _context.Owners.DeleteOneAsync(o => o.IdOwner == id);
        }
    }
}
