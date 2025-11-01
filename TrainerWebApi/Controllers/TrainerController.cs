using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainerLibrary.Repos;
using TrainerLibrary.Models;
namespace TrainerWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        ITrainerRepository trainerRepo;
        public TrainerController(ITrainerRepository repository)
        {
            trainerRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Trainer> trainers = await trainerRepo.GetAllTrainersAsync();
            return Ok(trainers);
        }
        [HttpGet("{trainerid}")]
        public async Task<ActionResult> Get(int trainerid)
        {
            try
            {
                Trainer trainer = await trainerRepo.GetTrainerAsync(trainerid);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByType/{Type}")]
        public async Task<ActionResult> GetByType(string type)
        {
            try
            {
                List<Trainer> trainers = await trainerRepo.GetTrainersByTypeAsync(type);
                return Ok(trainers);
            }
            catch (TrainerException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost("{token}")]
        public async Task<ActionResult> Post(string token,Trainer trainer)
        {
            try
            {

                await trainerRepo.NewTrainerAsync(trainer);
                HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5084/api/training/") };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                client.PostAsJsonAsync("Trainer", new { trainer.TrainerId });
                return Created($"api/trainer/{trainer.TrainerId}", trainer);
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{trainerid}")]
        public async Task<ActionResult> Put(int trainerid, Trainer trainer)
        {
            try
            {
                await trainerRepo.UpdateTrainerAsync(trainerid, trainer);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{trainerid}")]
        public async Task<ActionResult> Delete(int trainerid)
        {
            try
            {
                await trainerRepo.DeleteTrainerAsync(trainerid);
                return Ok();
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

