using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace BeFit.Models
{
    public class ExerciseEntryDto
    {
   
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }

        [Display(Name = "Obciążenie (kg)")]
        public double Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzenia w serii")]
        public int Reps { get; set; }
    }
}