using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace BeFit.Models
{
    public class TrainingSessionDto
    {
        [Display(Name = "Rozpoczęcie")]
        public DateTime StartDateTime { get; set; }

        [Display(Name = "Zakończenie")]
        public DateTime EndDateTime { get; set; }
    }
}