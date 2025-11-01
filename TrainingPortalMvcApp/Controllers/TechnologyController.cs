using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Security.Cryptography;
using TrainingPortalMvcApp.Models;

namespace TrainingPortalMvcApp.Controllers
{
    
        // GET: TechnologyController
        [Authorize]
        
        public class TechnologyController : Controller
        {
        HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5013/api/technology/") };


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
            List<Technology> technologies = await client.GetFromJsonAsync<List<Technology>>($"");
            return View(technologies);
        }

            // GET: TechnologyController/Details/5
            public async Task<ActionResult> Details(int techid)
            {
                Technology tech = await client.GetFromJsonAsync<Technology>($"{techid}");
            return View(tech);
            }

            // GET: TechnologyController/Create
            public ActionResult Create()
            {
                return View();
            }

            // POST: TechnologyController/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<ActionResult> Create(Technology technology)
            {

                await client.PostAsJsonAsync<Technology>("", technology);
                return RedirectToAction(nameof(Index));

            }

            // GET: TechnologyController/Edit/5
            [Route("Technology/Edit/{techid}")]
            public async Task<ActionResult> Edit(int techid)
            {
                Technology tech = await client.GetFromJsonAsync<Technology>($"{techid}");
                return View(tech);
            }

            // POST: TechnologyController/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Route("Technology/Edit/{techid}")]
            public async Task<ActionResult> Edit(int techid, Technology technology)
            {

                await client.PutAsJsonAsync<Technology>($"{techid}", technology);
                return RedirectToAction(nameof(Index));


            }

            // GET: TechnologyController/Delete/5
            [Route("Technology/Delete/{techid}")]
            [Authorize(Roles = "Admin")]
            public async Task<ActionResult> Delete(int techid)
            {
                Technology tech = await client.GetFromJsonAsync<Technology>($"{techid}");
            return View(tech);
            }

            // POST: TechnologyController/Delete/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Route("Technology/Delete/{techid}")]

            public async Task<ActionResult> Delete(int techid, IFormCollection collection)
            {

            await client.DeleteAsync($"{techid}");
            return RedirectToAction(nameof(Index));


            }
            public async Task<ActionResult> GetTechnologiesByLevel(string level)
            {
                List<Technology> tech = await client.GetFromJsonAsync<List<Technology>>($"ByLevel /{level}");
            return View(tech);
            }
        }
    }

