using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace art.Models
{
    public class Submission
    {
        [Key]  // Marks as primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Auto-increment
        public int Id { get; set; }

        // LINKS
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CompetitionId { get; set; }
        public Competition Competition { get; set; }

        // ARTWORK
        public string ImagePath { get; set; }

        public string Description { get; set; } // why painting is best
        public string Quote { get; set; }

        public DateTime SubmissionDate { get; set; }

        // EVALUATION (STAFF)
        public string? Grade { get; set; } // Best, Better, Good...
        public string? PositivePoints { get; set; }
        public string? NegativePoints { get; set; }
        public string? ImprovementAreas { get; set; }

        // EXHIBITION
        public bool IsExhibited { get; set; }
        public decimal? Price { get; set; }
        public bool IsSold { get; set; }
        public decimal? AmountPaidToStudent { get; set; }
    }
}