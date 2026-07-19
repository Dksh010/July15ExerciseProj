using July15.Data;
using July15.DTOs;
using July15.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace July15.Services
{
    public class ExerciseServices : IExerciseService
    {
        private readonly ExerciseContext _exerciseContext;
        public ExerciseServices (ExerciseContext contextFromOutside )
        {
            _exerciseContext = contextFromOutside;
        }
        public async Task<GymExercise> CreateNewExercise (CreateExerciseDTO newExerciseDTO )
        {
            var newExercise = new GymExercise
            {
                TargetSets = newExerciseDTO.TargetSets,
                MuscleGroup = newExerciseDTO.MuscleGroup,
                Name = newExerciseDTO.Name
            };
            _exerciseContext.GymExercises.Add( newExercise );
            await _exerciseContext.SaveChangesAsync();
            return newExercise;
        }

        public async Task<IEnumerable<GymExercise>> GetAllWorkouts ()
        {
            return await _exerciseContext.GymExercises.ToListAsync();
        }

        public async Task<GymExercise> UpdateExercise (int Id, UpdateExerciseDTO updateExerciseDTO)
        {
            var matchedExercise = await _exerciseContext.GymExercises.FirstOrDefaultAsync( e => e.Id == Id);

                matchedExercise.Name = updateExerciseDTO.Name;
            if ( matchedExercise == null )
            {
                return null!;

            }
            matchedExercise.TargetSets = updateExerciseDTO.TargetSets;
  
            await _exerciseContext.SaveChangesAsync();
            return matchedExercise;
        }

        public async Task<bool> DeleteAExercise (int Id )
        {
            var matchedExercise = await _exerciseContext.GymExercises.FirstOrDefaultAsync( e => e.Id == Id );
            if(matchedExercise == null )
            {
                return false;
            }
            _exerciseContext.GymExercises.Remove( matchedExercise );
            await _exerciseContext.SaveChangesAsync();
            return true;
        }
    }
}
