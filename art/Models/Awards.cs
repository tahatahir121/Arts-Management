using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace art.Models
{
    public class Award
    {
        [Key]  // Marks as primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Auto-increment
        public int Id { get; set; }

        // STUDENT
        public int StudentId { get; set; }
        public Student Student { get; set; }

        // COMPETITION
        public int CompetitionId { get; set; }
        public Competition Competition { get; set; }

        // AWARD DETAILS
        public string AwardName { get; set; }

        public DateTime AwardDate { get; set; }

        public string Remarks { get; set; }
    }
}