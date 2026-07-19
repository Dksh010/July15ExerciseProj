using July15.Enums;
using System.ComponentModel.DataAnnotations;

namespace July15.DTOs
{
    public class CreateExerciseDTO
    {
        [Required(ErrorMessage = "The name of the workout is required")]
        public string Name { get; set; } = string.Empty;
        [Range(1, 10, ErrorMessage = "The number of sets need to be valid")]
        public int TargetSets { get; set; }
        public MuscleGroup MuscleGroup { get; set; }
    }
}
