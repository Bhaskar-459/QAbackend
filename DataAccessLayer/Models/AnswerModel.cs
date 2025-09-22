using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace DataAccessLayer.Models
{
public class Answer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Response { get; set; }
        
        public int? AnsweredById { get; set; } // Foreign key

        [ForeignKey("AnsweredById")]
        public User? AnsweredBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign key to the related thread
        [Required]
        public int QAThreadId { get; set; }

        public bool IsModified { get; set; } = false;

        // Navigation property to the related thread
        [JsonIgnore]
        public QAThread Thread { get; set; }
    }
}