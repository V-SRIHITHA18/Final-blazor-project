using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingPortalMvcApp.Models;

namespace TrainingPortalMvcApp.Controllers
{
    [Authorize]
   

    public class TrainerController : Controller
    {
        HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5234/api/trainer/") };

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
            List<Trainer> trainers = await client.GetFromJsonAsync<List<Trainer>>($"");
            return View(trainers);
        }

        // GET: TrainerController/Details/5
        public async Task<ActionResult> Details(int trainerid)
        {
            Trainer trainer = await client.GetFromJsonAsync<Trainer>($"{trainerid}");
            return View(trainer);
        }

        // GET: TrainerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TrainerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Trainer trainer)
        {

            await client.PostAsJsonAsync<Trainer>("", trainer);
            return RedirectToAction(nameof(Index));

        }

        // GET: TrainerController/Edit/5
        [Route("Trainer/Edit/{trainerid}")]
        public async Task<ActionResult> Edit(int trainerid)
        {
            Trainer trainer = await client.GetFromJsonAsync<Trainer>($"{trainerid}");
            return View(trainer);
        }

        // POST: TrainerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Trainer/Edit/{trainerid}")]
        public async Task<ActionResult> Edit(int trainerid, Trainer trainer)
        {

            await client.PutAsJsonAsync<Trainer>($"{trainerid}", trainer);
            return RedirectToAction(nameof(Index));

        }

        // GET: TrainerController/Delete/5
        [Route("Trainer/Delete/{trainerid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int trainerid)
        {
            Trainer trainer = await client.GetFromJsonAsync<Trainer>($"{trainerid}");
           
            return View(trainer);
        }

        // POST: TrainerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Trainer/Delete/{trainerid}")]
        public async Task<ActionResult> Delete(int trainerid, IFormCollection collection)
        {

            await client.DeleteAsync($"{trainerid}");
            return RedirectToAction(nameof(Index));

        }
        public async Task<ActionResult> GetTrainersByType(string type)
        {
            List<Trainer> trainers = await client.GetFromJsonAsync<List<Trainer>>($"ByType /{type}");
            return View(trainers);
        }
    }
}


