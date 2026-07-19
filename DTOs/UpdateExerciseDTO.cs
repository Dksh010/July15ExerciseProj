using July15.Enums;
using System.ComponentModel.DataAnnotations;

namespace July15.DTOs
{
    public class UpdateExerciseDTO
    {
        [Required(ErrorMessage = "The name is required")]
        public string Name { get; set; } = string.Empty;
        [Required( ErrorMessage = "The set number is required" )]
        [Range(1, 100, ErrorMessage = "Needds to be between 1 and 100")]
        public int TargetSets { get; set; }
    }
}
