using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorApp.Models;

namespace TrainingPortalBlazorApp.Pages.Trainings
{
    [Authorize]
    public  partial class ByStatus
    {
        [Parameter]
        public string Status { get; set; }
        [Parameter]
        public int TId { get; set; }
        List<Trainee> Trainees;
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TraineeAPI");
            await GetAllTrainees();
        }
        private async Task GetAllTrainees()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Trainees = await client.GetFromJsonAsync<List<Models.Trainee>>($"ByStatus/{Status}");
        }

    }
}

