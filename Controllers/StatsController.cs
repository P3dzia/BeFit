using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize] 
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

           
            var dateLimit = DateTime.Now.AddDays(-28);

            var stats = await _context.ExerciseEntries
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
               
                .Where(e => e.TrainingSession.StartDateTime >= dateLimit && e.UserId == userId)
                .GroupBy(e => e.ExerciseType.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseName = g.Key,
                    TimesPerformed = g.Count(),
                   
                    TotalReps = g.Sum(x => x.Sets * x.Reps),
                    MaxWeight = g.Max(x => x.Weight),
                    AvgWeight = g.Average(x => x.Weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}