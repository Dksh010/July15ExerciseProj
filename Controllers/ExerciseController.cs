using July15.DTOs;
using July15.Models;
using July15.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace July15.Controllers
{
    [Route( "api/[controller]" )]
    [ApiController]
    public class ExerciseController : ControllerBase
    {
        private readonly IExerciseService _exerciseService;

        public ExerciseController (IExerciseService serviceFromOutside )
        {
            _exerciseService = serviceFromOutside;
        }

        [HttpGet( "list" )]
        public async Task<ActionResult<IEnumerable<GymExercise>>> GetAllWorkouts ()
        {
            var result = await _exerciseService.GetAllWorkouts();
            if ( result == null )
            {
                return NotFound();
            }
            return Ok( result );
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddWorkout ( [FromBody] CreateExerciseDTO newexerciseDTO )
        {
            if ( !ModelState.IsValid )
            {
                return BadRequest( ModelState );
            }

           await _exerciseService.CreateNewExercise( newexerciseDTO );
            return Ok( newexerciseDTO );
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<GymExercise>> UpdateAnExercice (int id, [FromBody]UpdateExerciseDTO updateexerciseDTO )
        {
            if ( !ModelState.IsValid )
            {
                return BadRequest( ModelState );
            }

            var result = await _exerciseService.UpdateExercise( id, updateexerciseDTO );
            if(result == null )
            {
                return NotFound( $"The id {id} is not linked to any existing exercise" );
            }
            return Ok( result );
        }
        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> DeleteExercise (int id )
        {
            var result = await _exerciseService.DeleteAExercise( id );
           
            if (result == false )
            {
                return NotFound();
            }
            return Ok( new
            {
                Message = $"The content of the ID {id} was removed"
            } );
        }

    }
}
