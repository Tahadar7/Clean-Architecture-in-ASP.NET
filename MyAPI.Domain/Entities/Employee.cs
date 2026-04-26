using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MyAPI.Domain.Entities
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(100)]
        public string? Position { get; set; }
        [MaxLength(50)]
        [EmailAddress]
        public string? Email { get; set; }
        [MaxLength(15)]
        public string? PhoneNumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt {get; set;}
        [MaxLength(50)]
        public string? City { get; set; }
    }
}
