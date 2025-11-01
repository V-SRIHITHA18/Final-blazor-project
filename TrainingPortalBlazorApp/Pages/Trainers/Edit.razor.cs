using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorApp.Models;
namespace TrainingPortalBlazorApp.Pages.Trainers
{
    [Authorize]
    public  partial class Edit
    {

        [Parameter]
        public int trainerid { get; set; }
        public Trainer trainer { get; set; } = new Trainer();
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public NavigationManager NavManager { get; set; }
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainerAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainer = await client.GetFromJsonAsync<Trainer>(trainerid.ToString());
        }
        private async Task UpdateTrainer()
        {
            await client.PutAsJsonAsync(trainerid.ToString(), trainer);
            NavManager.NavigateTo("/trainers");
        }
    }
}

