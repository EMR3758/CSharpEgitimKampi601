// MongoDB ile çalışmak için gerekli BSON sınıflarını ekler
using MongoDB.Bson;

// MongoDB sunucusuna bağlanmak ve işlemler yapmak için gerekli sınıflar
using MongoDB.Driver;

// Temel .NET kütüphaneleri
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi601.Services
{
    // MongoDB bağlantısını yöneten servis sınıfı
    public class MongoDbConnection
    {
        // Bağlanılan MongoDB veritabanını temsil eden alan
        private IMongoDatabase _database;

        // Constructor → sınıf oluşturulduğunda otomatik çalışır
        public MongoDbConnection()
        {
            // MongoDB sunucusuna bağlanmak için client nesnesi oluşturulur
            // localhost:27017 → MongoDB’nin varsayılan adresi ve portu
            var client = new MongoClient("mongodb://localhost:27017/");

            // Db601Customer isimli veritabanına bağlanılır
            // Eğer veritabanı yoksa MongoDB otomatik oluşturur
            _database = client.GetDatabase("Db601Customer");
        }

        // Customers koleksiyonunu (tablo gibi düşünebilirsin) döndüren metot
        public IMongoCollection<BsonDocument> GetCustomersCollection()
        {
            // Customers isimli koleksiyon alınır
            // BsonDocument → verilerin JSON benzeri tutulmasını sağlar
            return _database.GetCollection<BsonDocument>("Customers");
        }
    }
}
