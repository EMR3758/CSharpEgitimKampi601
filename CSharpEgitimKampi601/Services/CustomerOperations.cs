// Customer entity sınıfını kullanmak için
using CSharpEgitimKampi601.Entities;

// MongoDB için gerekli sınıflar
using MongoDB.Bson;
using MongoDB.Driver;

// Temel C# kütüphaneleri
using System;
using System.Collections.Generic;

namespace CSharpEgitimKampi601.Services
{
    // Bu sınıf MongoDB üzerindeki Customer CRUD işlemlerini yapar
    public class CustomerOperations
    {
        // =========================
        // MÜŞTERİ EKLEME
        // =========================
        public void AddCustomer(Customer customer)
        {
            // MongoDB bağlantı sınıfından nesne oluşturulur
            var connection = new MongoDbConnection();

            // Customers koleksiyonu alınır
            var customerCollection = connection.GetCustomersCollection();

            // MongoDB'ye gönderilecek doküman oluşturulur
            var document = new BsonDocument
            {
                // Alan adı - Değer şeklinde veri eklenir
                {"CustomerName", customer.CustomerName},
                {"CustomerSurname", customer.CustomerSurname},
                {"CustomerCity", customer.CustomerCity},
                {"CustomerBalance", customer.CustomerBalance},
                {"CustomerShoppingCount", customer.CustomerShoppingCount}
            };

            // Doküman MongoDB'ye eklenir
            customerCollection.InsertOne(document);
        }

        // =========================
        // TÜM MÜŞTERİLERİ GETİR
        // =========================
        public List<Customer> GetAllCustomer()
        {
            // MongoDB bağlantısı
            var connection = new MongoDbConnection();

            // Customers koleksiyonu
            var customerCollection = connection.GetCustomersCollection();

            // Tüm kayıtları getir (boş filtre = hepsi)
            var customers = customerCollection.Find(new BsonDocument()).ToList();

            // MongoDB'den gelen verileri C# List'e çevirmek için
            List<Customer> customerList = new List<Customer>();

            // Her MongoDB kaydı tek tek gezilir
            foreach (var c in customers)
            {
                // MongoDB dokümanı → Customer nesnesi
                customerList.Add(new Customer
                {
                    // MongoDB otomatik oluşturduğu _id
                    CustomerId = c["_id"].ToString(),

                    CustomerName = c["CustomerName"].ToString(),
                    CustomerSurname = c["CustomerSurname"].ToString(),
                    CustomerCity = c["CustomerCity"].ToString(),

                    // String → decimal dönüşümü
                    CustomerBalance = decimal.Parse(c["CustomerBalance"].ToString()),

                    // String → int dönüşümü
                    CustomerShoppingCount = int.Parse(c["CustomerShoppingCount"].ToString())
                });
            }

            // Liste geri döndürülür
            return customerList;
        }

        // =========================
        // MÜŞTERİ SİL
        // =========================
        public void DeleteCustomer(string id)
        {
            // MongoDB bağlantısı
            var connection = new MongoDbConnection();

            // Customers koleksiyonu
            var customerCollection = connection.GetCustomersCollection();

            // _id alanına göre filtre oluşturulur
            var filter = Builders<BsonDocument>.Filter
                .Eq("_id", ObjectId.Parse(id));

            // Filtreye uyan tek kayıt silinir
            customerCollection.DeleteOne(filter);
        }

        // =========================
        // MÜŞTERİ GÜNCELLE
        // =========================
        public void UpdateCustomer(Customer customer)
        {
            // MongoDB bağlantısı
            var connection = new MongoDbConnection();

            // Customers koleksiyonu
            var customerCollection = connection.GetCustomersCollection();

            // Güncellenecek kaydı _id ile bul
            var filter = Builders<BsonDocument>.Filter
                .Eq("_id", ObjectId.Parse(customer.CustomerId));

            // Güncellenecek alanlar belirlenir
            var updatedValue = Builders<BsonDocument>.Update
                .Set("CustomerName", customer.CustomerName)
                .Set("CustomerSurname", customer.CustomerSurname)
                .Set("CustomerCity", customer.CustomerCity)
                .Set("CustomerBalance", customer.CustomerBalance)
                // ⚠️ Alandaki isim koleksiyondakiyle aynı olmalı
                .Set("CustomerShoppingCount", customer.CustomerShoppingCount);

            // Güncelleme işlemi
            customerCollection.UpdateOne(filter, updatedValue);
        }

        // =========================
        // ID'YE GÖRE MÜŞTERİ GETİR
        // =========================
        public Customer GetCustomerById(string id)
        {
            // MongoDB bağlantısı
            var connection = new MongoDbConnection();

            // Customers koleksiyonu
            var customerCollection = connection.GetCustomersCollection();

            // _id alanına göre filtre
            var filter = Builders<BsonDocument>.Filter
                .Eq("_id", ObjectId.Parse(id));

            // MongoDB'den tek kayıt alınır
            var result = customerCollection.Find(filter).FirstOrDefault();

            // MongoDB dokümanı → Customer nesnesi
            return new Customer
            {
                CustomerId = id,
                CustomerName = result["CustomerName"].ToString(),
                CustomerSurname = result["CustomerSurname"].ToString(),
                CustomerCity = result["CustomerCity"].ToString(),
                CustomerBalance = decimal.Parse(result["CustomerBalance"].ToString()),
                CustomerShoppingCount = int.Parse(result["CustomerShoppingCount"].ToString())
            };
        }
    }
}
