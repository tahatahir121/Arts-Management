using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace art.Models
{
    public class Exhibition
    {
        [Key]  // Marks as primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Auto-increment
        public int Id { get; set; }

        public string ExhibitionName { get; set; }

        public DateTime ExhibitionDate { get; set; }

        public string Location { get; set; }

        public string Description { get; set; }
    }
}