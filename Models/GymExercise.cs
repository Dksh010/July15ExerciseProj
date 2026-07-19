using July15.Enums;

namespace July15.Models
{
    public class GymExercise
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TargetSets { get; set; }
        public MuscleGroup MuscleGroup { get; set; }
    }
}
