using MongoDB.Driver;
using MongoCRUDWeb.Models;

namespace MongoCRUDWeb.Services
{
    public class MongoDBService
    {
        private readonly IMongoCollection<User> _usersCollection;

        public MongoDBService()
        {
            var client = new MongoClient("mongodb://localhost:27017");

            var database = client.GetDatabase("testdb");

            _usersCollection =
                database.GetCollection<User>("users");
        }

        public IMongoCollection<User> GetCollection()
        {
            return _usersCollection;
        }
    }
}