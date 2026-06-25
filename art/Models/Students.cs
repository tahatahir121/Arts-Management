using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace art.Models
{
    public class Student
    {
        [Key]  // Marks as primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Auto-increment
        public int Id { get; set; }

        // Login details
        public string Username { get; set; }
        public string Password { get; set; }

        // Personal details
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        // Admission details
        public DateTime AdmissionDate { get; set; }
        public string Course { get; set; }
        public string Batch { get; set; }
        public string RollNumber { get; set; }
    }
}