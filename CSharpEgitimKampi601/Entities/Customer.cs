// MongoDB ObjectId türü için
using MongoDB.Bson;

// MongoDB attribute (etiket) kullanımı için
using MongoDB.Bson.Serialization.Attributes;

namespace CSharpEgitimKampi601.Entities
{
    // Bu sınıf MongoDB'deki Customer koleksiyonunun C# karşılığıdır
    public class Customer
    {
        // =========================
        // MONGODB PRIMARY KEY
        // =========================

        // Bu alan MongoDB'de _id olarak tutulur
        [BsonId]

        // MongoDB'deki ObjectId → C# tarafında string olarak kullanılır
        [BsonRepresentation(BsonType.ObjectId)]
        public string CustomerId { get; set; }

        // =========================
        // MÜŞTERİ ADI
        // =========================
        public string CustomerName { get; set; }

        // =========================
        // MÜŞTERİ SOYADI
        // =========================
        public string CustomerSurname { get; set; }

        // =========================
        // MÜŞTERİ ŞEHRİ
        // =========================
        public string CustomerCity { get; set; }

        // =========================
        // MÜŞTERİ BAKİYESİ
        // =========================
        public decimal CustomerBalance { get; set; }

        // =========================
        // ALIŞVERİŞ SAYISI
        // =========================
        public int CustomerShoppingCount { get; set; }
    }
}
