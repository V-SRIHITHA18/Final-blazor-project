using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using TrainingPortalMvcApp.Models;
using static System.Net.WebRequestMethods;

namespace TrainingPortalMvcApp.Controllers
{
    [Authorize]
    

    public class TrainingController : Controller
    {
        HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5084/api/training/") };
        HttpClient client1 = new HttpClient { BaseAddress = new Uri("http://localhost:5084/api/trainee/") };


        public async Task<ActionResult> Index()
        {
            string token = HttpContext.Session.GetString("token");
            if (string.IsNullOrEmpty(token))
            {
                HomeController homeController = new HomeController();
                homeController.Index();
                token = HttpContext.Session.GetString("token");
            }
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            List<Training> trainings = await client.GetFromJsonAsync<List<Training>>("");
            return View(trainings);
        }

        

        // GET: TrainingController/Details/5
        public async Task<ActionResult> Details(int trainingid)
        {
            Training training = await client.GetFromJsonAsync<Training>($"{trainingid}");
            return View(training);
        }

        // GET: TrainingController/Create

        public ActionResult Create()
        {
            return View();
        }

        // POST: TrainingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<ActionResult> Create(Training training)
        {

           

            await client.PostAsJsonAsync<Training>("", training);
   
            return RedirectToAction(nameof(Index));

        }

        // GET: TrainingController/Edit/5
        [Route("Training/Edit/{trainingid}")]
        public async Task<ActionResult> Edit(int trainingid)
        {
            Training training = await client.GetFromJsonAsync<Training>($"{trainingid}");
            return View(training);
        }

        // POST: TrainingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Training/Edit/{trainingid}")]
        public async Task<ActionResult> Edit(int trainingid, Training training)
        {

            await client.PutAsJsonAsync<Training>($"{trainingid}",training);
            return RedirectToAction(nameof(Index));

        }

        // GET: TrainingController/Delete/5

        [Route("Training/Delete/{trainingid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int trainingid)
        {
            Training training = await client.GetFromJsonAsync<Training>($"{trainingid}");
            return View(training);
        }

        // POST: TrainingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Training/Delete/{trainingid}")]
        public async Task<ActionResult> Delete(int trainingid, IFormCollection collection)
        {

            await client.DeleteAsync($"{trainingid}");
            return RedirectToAction(nameof(Index));

        }
        public async Task<ActionResult> Trainings(int trainerid)
        {
            List<Training> training = await client.GetFromJsonAsync<List<Training>>($"ByTrainer/{trainerid}");
            return View(training);
        }
        public async Task<ActionResult> Technologies(int techid)
        {
            List<Training> training = await client.GetFromJsonAsync<List<Training>>($"ByTechnology/{techid}");
            return View(training);
        }
        public async Task<ActionResult> Trainees(int tid, int eid)
        {


            List<Trainee> trainees;

            string token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))

            {

                HomeController homeController = new HomeController();

                homeController.Index();

                token = HttpContext.Session.GetString("token");

            }

            client1.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try

            {

                trainees = await client1.GetFromJsonAsync<List<Trainee>>("");

            }

            catch (Exception)

            {

                trainees = new List<Trainee>();

            }

            TempData["TrainingId"] = tid;
            TempData["EmpId"] = eid;

            return View(trainees);
        }
        public async Task<ActionResult> CreateTrainee(int tid, int eid)
        {
           
            Trainee trainee = new Trainee();
            trainee.TrainingId = tid;
            trainee.EmpId = eid;
            return View(trainee);
        }
        [HttpPost]
        public async Task<ActionResult> CreateTrainee(Trainee trainee)
        {
          
            await client1.PostAsJsonAsync<Trainee>("", trainee);
            return RedirectToAction("Trainees", new { tid = trainee.TrainingId, eid = trainee.EmpId });
        }

        public async Task<ActionResult> TraineeDetails(int tid, int eid)
        {
            Trainee trainee = await client1.GetFromJsonAsync<Trainee>($"{tid}/{eid}");
            return View(trainee);

        }
        [Route("Training/EditTrainee/{tid}/{eid}")]
        public async Task<ActionResult> EditTrainee(int tid, int eid)
        {
            Trainee trainee = await client1.GetFromJsonAsync<Trainee>($"{tid}/{eid}");
            return View(trainee);
        }
        [HttpPost]
        [Route("Training/EditTrainee/{tid}/{eid}")]
        public async Task<ActionResult> EditTrainee(int tid, int eid, Trainee trainee)
        {
            await client1.PutAsJsonAsync<Trainee>($"{tid}/{eid}", trainee);
            return RedirectToAction("Trainees", new { tid = trainee.TrainingId, eid = trainee.EmpId });
        }
        [Route("Training/DeleteTrainee/{tid}/{eid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteTrainee(int tid, int eid)
        {
            Trainee trainee = await client1.GetFromJsonAsync<Trainee>($"{tid}/{eid}");
            return View(trainee);
        }

        [HttpPost]
        [Route("Training/DeleteTrainee/{tid}/{eid}")]
        public async Task<ActionResult> DeleteTrainee(int tid, int eid, Trainee trainee)
        {
            await  client1.DeleteAsync($"{tid}/{eid}");
            return RedirectToAction("Trainees", new { tid = trainee.TrainingId, eid = trainee.EmpId });
        }

        public async Task<ActionResult> ByStatus(string status)
        {
            List<Trainee> statuss = await client1.GetFromJsonAsync<List<Trainee>>($"ByStatus/{status}");
            return View(statuss);
        }

        public async Task<ActionResult> ByTraining(int tid)
        {
            List<Trainee> status1 = await client1.GetFromJsonAsync<List<Trainee>>($"ByTraining/{tid}");
            return View(status1);
        }

        public async Task<ActionResult> ByEmployee(int eid)
        {
            List<Trainee> status1 = await client1.GetFromJsonAsync<List<Trainee>>($"ByEmployee/{eid}");
            return View(status1);
        }

    }
}





