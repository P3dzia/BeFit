using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 50 znaków.")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; }
        [Display(Name = "Opis ćwiczenia")]
        public string? Description { get; set; }
        
        public virtual ICollection<ExerciseEntry>? ExerciseEntries { get; set; }
    }
}