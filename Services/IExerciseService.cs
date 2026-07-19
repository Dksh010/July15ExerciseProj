using July15.DTOs;
using July15.Models;

namespace July15.Services
{
    public interface IExerciseService
    {
        public Task<GymExercise> CreateNewExercise ( CreateExerciseDTO newExerciseDTO );
        public Task<IEnumerable<GymExercise>> GetAllWorkouts ();
        public Task<GymExercise> UpdateExercise ( int Id , UpdateExerciseDTO updateExerciseDTO );
        public Task<bool> DeleteAExercise ( int Id );
    }
}
