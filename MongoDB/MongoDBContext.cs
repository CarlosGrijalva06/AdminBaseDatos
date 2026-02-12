using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoDB
{
    public class MongoDbContext
    {
        private static MongoDbContext _instance;
        private readonly IMongoDatabase _database;

        private MongoDbContext()
        {
            // Usa "mongodb://localhost:27017" si es local o tu cadena de Atlas
            var client = new MongoClient("mongodb://localhost:27017");
            _database = client.GetDatabase("AduanaLaredoDB");
        }

        public static MongoDbContext Instance => _instance ?? (_instance = new MongoDbContext());
        public IMongoDatabase Database => _database;
    }
}
