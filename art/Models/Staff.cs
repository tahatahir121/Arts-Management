using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace art.Models
{
    public class Staff
    {
        [Key]  // Marks as primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Auto-increment
        public int Id { get; set; }

        // Login details

        public string Username { get; set; }

        public string Password { get; set; }

        // Personal details
        public string Name { get; set; }
        public DateTime DOB { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        // Work details
        public DateTime JoiningDate { get; set; }
        public string ClassHandled { get; set; }
        public string Subject { get; set; }
        public string Remarks { get; set; }
    }
}