using July15.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
namespace July15.Data
{
    public class ExerciseContext : DbContext
    {
        public ExerciseContext (DbContextOptions<ExerciseContext> options) : base( options )
        {
        }
        public DbSet<GymExercise> GymExercises { get; set; }
    }
}
