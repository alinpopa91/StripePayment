using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace StripePayment.Domain.Entities
{
    // Models/PaidFile.cs
    public class PaidFile
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("documentId")]
        public string DocumentId { get; set; }

        [BsonElement("fileName")]
        public string FileName { get; set; }

        [BsonElement("blobPath")]
        public string BlobPath { get; set; } // ex: "files/manual.pdf"

        [BsonElement("price")]
        public decimal Price { get; set; }   // în RON
    }


}
