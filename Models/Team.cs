using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FinalExamWebbApp.Models.Common;

namespace FinalExamWebbApp.Models
{
    public class Team : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        [MaxLength(50)]
        public string Profession { get; set; }

        [NotMapped]
        public IFormFile ImagePath { get; set; }
    }
}
