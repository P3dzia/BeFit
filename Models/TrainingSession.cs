using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Display(Name = "Rozpoczęcie")]
        [DataType(DataType.DateTime)]
        public DateTime StartDateTime { get; set; }

        [Display(Name = "Zakończenie")]
        [DataType(DataType.DateTime)]
        public DateTime EndDateTime { get; set; }

        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }
        
        public virtual ICollection<ExerciseEntry>? ExerciseEntries { get; set; }
    }
}