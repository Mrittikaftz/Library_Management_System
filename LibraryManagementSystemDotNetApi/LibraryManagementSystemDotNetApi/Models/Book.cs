using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemDotNetApi.Models
{
    public class Book
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ? Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Title { get; set; }

        [Required]
        [StringLength(100)]
        public string? Author { get; set; }

        [BsonRepresentation(BsonType.String)]
        public Genre Genre { get; set; }

        public List<string> Tags { get; set; } = new();

        [StringLength(100)]
        public string? Publisher { get; set; }

        public bool IsAvailable { get; set; }
    }

    public enum Genre
    {
        Fiction,
        NonFiction,
        Science,
        History,
        Biography,
        Fantasy,
        Mystery
    }
}