using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;
namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainingController : ControllerBase
    {
        ITrainingRepository trainingRepo;


        public TrainingController(ITrainingRepository Repository)
        {
            trainingRepo = Repository;

        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            List<Training> trainings = await trainingRepo.GetAllTrainingsAsync();
            return Ok(trainings);
        }

        [HttpGet("{trainingid}")]

        public async Task<ActionResult> Get(int trainingid)
        {
            try
            {
                Training training = await trainingRepo.GetTrainingAsync(trainingid);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByTrainer/{trainerid}")]
        public async Task<ActionResult> TrainingsByTrainer(int  trainerid)
        {
            try
            {
                List<Training> trainings = await trainingRepo.GetAllTrainingsByTrainerAsync(trainerid);
                return Ok(trainings);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByTechnology/{techid}")]
        public async Task<ActionResult> TechnologiesinTraining(int techid)
        {
            try
            {
                List<Training> trainings = await trainingRepo.GetAllTechnologiesInTrainingAsync(techid);
                return Ok(trainings);

            }
            catch (TrainingException ex) {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]

        public async Task<ActionResult> Post(Training training)
        {
            try
            {
                await trainingRepo.NewTrainingAsync(training);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Technology")]
        public async Task<ActionResult> Post(Technology technology)
        {
            try
            {
                await trainingRepo.InsertTechnologyAsync(technology);
                return Ok(technology);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Trainer")]
        public async Task<ActionResult> Post(Trainer trainer)
        {
            try
            {
                await trainingRepo.InsertTrainerAsync(trainer);
               
                return Ok(trainer);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{trainingid}")]

        public async Task<ActionResult> Put(int trainingid, Training training1)
        {
            try
            {
                await trainingRepo.UpdateTrainingAsync(trainingid, training1);
                return Ok(training1);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{trainingid}")]
      

        public async Task<ActionResult> Delete(int trainingid)
        {
            try
            {
                await trainingRepo.DeleteTrainingAsync(trainingid);
                return Ok();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

