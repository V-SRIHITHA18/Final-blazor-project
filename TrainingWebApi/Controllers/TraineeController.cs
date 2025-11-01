using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TraineeController : ControllerBase
    {
        ITraineeRepository traineeRepo;


        public TraineeController(ITraineeRepository Repository)
        {
            traineeRepo = Repository;

        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            List<Trainee> trainees = await traineeRepo.GetAllTraineesAsync();
            return Ok(trainees);
        }

        [HttpGet("{tid}/{eid}")]

        public async Task<ActionResult> GetTrainee(int tid,int eid)
        {
            try
            {
                Trainee trainee = await traineeRepo.GetTraineeAsync(tid,eid);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByStatus/{status}")]
        public async Task<ActionResult> TraineesByStatus(string status)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetTraineesByStatusAsync(status);
                return Ok(trainees);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByTraining/{tid}")]
        public async Task<ActionResult> TrainingsByTrainee(int tid)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetAllTrainingsByTraineeAsync(tid);
                return Ok(trainees);

            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByEmployee/{eid}")]
        public async Task<ActionResult> TraineesByEmployee(int eid)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetAllTraineesByEmployeeAsync(eid);
                return Ok(trainees);

            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]

        public async Task<ActionResult> Post(Trainee trainee)
        {
            try
            {
                await traineeRepo.NewTraineeAsync(trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Employee")]
        public async Task<ActionResult> Post(Employee employee)
        {
            try
            {
                await traineeRepo.InsertEmployeeAsync(employee);
                return Ok(employee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{tid}/{eid}")]

        public async Task<ActionResult> Put(int tid,int eid, Trainee trainee)
        {
            try
            {
                await traineeRepo.UpdateTraineeAsync(tid, eid,trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{tid}/{eid}")]
       

        public async Task<ActionResult> Delete(int tid,int eid)
        {
            try
            {
                await traineeRepo.DeleteTraineeAsync(tid,eid);
                return Ok();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

