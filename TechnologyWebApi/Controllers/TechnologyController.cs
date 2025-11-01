using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechnologyLibrary.Repos;
using TechnologyLibrary.Models;
namespace TechnologyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnologyController : ControllerBase
    {
        ITechnologyRepository technologyRepo;
        public TechnologyController(ITechnologyRepository repository)
        {
            technologyRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Technology> technologies = await technologyRepo.GetAllTechnologiesAsync();
            return Ok(technologies);
        }
        [HttpGet("{techid}")]
        public async Task<ActionResult> Get(int techid)
        {
            try
            {
                Technology technology = await technologyRepo.GetTechnologyAsync(techid);
                return Ok(technology);
            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet("ByLevel/{level}")]
        public async Task<ActionResult> GetByLevel(string level)
        {
            try
            {
                List<Technology> technologies = await technologyRepo.GetTechnologiesByLevelAsync(level);
                return Ok(technologies);
            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }




        }
        [HttpPost("{token}")]

        public async Task<ActionResult> Post(string token,Technology technology)
        {
            try
            {
                await technologyRepo.NewTechnologyAsync(technology);
                HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5084/api/training/") };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                client.PostAsJsonAsync("Technology", new { technology.TechnologyId });
                return Created($"api/technology/{technology.TechnologyId}", technology);
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{techid}")]
        public async Task<ActionResult> Put(int techid, Technology technology)
        {
            try
            {
                await technologyRepo.UpdateTechnologyAsync(techid,technology);
                return Ok(technology);
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{techid}")]
        public async Task<ActionResult> Delete(int techid)
        {
            try
            {
                await technologyRepo.DeleteTechnologyAsync(techid);
                return Ok();
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

