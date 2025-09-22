using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DataAccessLayer.Models
{
    public class QAThread
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Question { get; set; }

        [Required]
        public int ? AskedById { get; set; } // Foreign key

        [ForeignKey("AskedById")]
        public User ? AskedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsModified { get; set; } = false;

        // Navigation property for answers
        public List<Answer>? Answers { get; set; } =  new List<Answer>();

        public bool IsEnded { get; set; } = false;
    }
    
}