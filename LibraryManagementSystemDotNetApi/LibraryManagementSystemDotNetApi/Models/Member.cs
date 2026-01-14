using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace LibraryManagementSystemDotNetApi.Models
{
    public class Member
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [Required]
        [StringLength(100)]
        public string? FullName { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(15)]
        public string? Phone {  get; set; }
        [BsonRepresentation(BsonType.String)]
        public MembershipType MembershipType { get; set; }
        public DateTime JoinDate { get; set; }
        public bool isActive { get; set; }
        public List<string> ? BorrowebbookIds { get; set; }
        
    }
    public enum MembershipType
    {
        Basic,
        Premium,
        Student,
        Staff
    }

}
