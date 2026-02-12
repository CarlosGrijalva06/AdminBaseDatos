using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoDB
{
    public class ReferenciaRepository
    {
        private readonly IMongoCollection<ReferenciaAduanal> _collection;

        public ReferenciaRepository()
        {
            var db = MongoDbContext.Instance.Database;
            _collection = db.GetCollection<ReferenciaAduanal>("Referencias");
        }

        public void Create(ReferenciaAduanal data) => _collection.InsertOne(data);
        public List<ReferenciaAduanal> GetAll() => _collection.Find(_ => true).ToList();
        public void Update(string id, ReferenciaAduanal data) => _collection.ReplaceOne(r => r.Id == id, data);
        public void Delete(string id) => _collection.DeleteOne(r => r.Id == id);
    }
}
