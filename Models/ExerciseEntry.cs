using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace BeFit.Models
{
    public class ExerciseEntry
    {
        public int Id { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        public virtual ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }
        public virtual TrainingSession? TrainingSession { get; set; }

        [Display(Name = "Obciążenie (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzenia w serii")]
        public int Reps { get; set; }
        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }
    }
}