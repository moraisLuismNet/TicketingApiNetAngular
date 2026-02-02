using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MongoDB.Driver;
using TicketingApiNet.Domain.Common;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Infrastructure.Persistence.MongoDb
{
    public class MongoRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly IMongoCollection<T> _collection;

        public MongoRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<T>(typeof(T).Name + "s");
        }

        public MongoRepository(IMongoDatabase database, string collectionName)
        {
            _collection = database.GetCollection<T>(collectionName);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _collection.Find(e => e.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _collection.Find(predicate).ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            // For Mongo, we might need to handle AutoIncrement ID manually if we use int Id.
            // Or use ObjectId. But BaseEntity has int Id.
            // Assumption: Id generation is handled elsewhere or we generate a random int/sequence.
            // For simplicity, let's assume client provides ID or we find max.
            
            if (entity.Id == 0)
            {
                 var sort = Builders<T>.Sort.Descending(e => e.Id);
                 var last = await _collection.Find(_ => true).Sort(sort).Limit(1).FirstOrDefaultAsync();
                 entity.Id = (last?.Id ?? 0) + 1;
            }

            await _collection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            await _collection.ReplaceOneAsync(e => e.Id == entity.Id, entity);
        }

        public async Task DeleteAsync(T entity)
        {
            await _collection.DeleteOneAsync(e => e.Id == entity.Id);
        }
    }
}
