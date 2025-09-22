using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

using Shared.Enums;

namespace DataAccessLayer.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; }

        [Required]
        [JsonIgnore] // Don't serialize password
        public string Password { get; set; }

        public UserRole Role { get; set; } = UserRole.Unregistered;

        public WriteAccess WriteAccess { get; set; } = WriteAccess.ReadOnly;

        public Status ApprovalStatusForUser { get; set; } = Status.Pending;

        public Status ApprovalStatusForAdmin { get; set; } = Status.NotApplied;

        // Navigation properties (optional)
        [JsonIgnore]
        public List<QAThread> QuestionsAsked { get; set; }
        
        [JsonIgnore]
        public List<Answer> AnswersGiven { get; set; }
    }
}