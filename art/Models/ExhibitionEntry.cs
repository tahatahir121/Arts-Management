using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace art.Models
{
    public class ExhibitionEntry
    {
        [Key]  // Marks as primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Auto-increment
        public int Id { get; set; }

        // SUBMISSION
        public int SubmissionId { get; set; }
        public Submission Submission { get; set; }

        // EXHIBITION
        public int ExhibitionId { get; set; }
        public Exhibition Exhibition { get; set; }

        // PRICE INFO
        public decimal StudentQuotedPrice { get; set; }

        // SALE STATUS
        public string Status { get; set; } // Sold / Unsold

        public decimal? SoldPrice { get; set; }

        // CUSTOMER
        public string? CustomerName { get; set; }

        public string? CustomerPhone { get; set; }

        // PAYMENT TO STUDENT
        public string PaymentStatus { get; set; } // Paid / Not Paid

        // DATE
        public DateTime SentDate { get; set; }
    }
}