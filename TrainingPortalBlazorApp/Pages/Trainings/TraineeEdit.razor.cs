using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorApp.Models;

namespace TrainingPortalBlazorApp.Pages.Trainings
{
    [Authorize]
    public  partial class TraineeEdit
    {
        public Trainee trainee { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public NavigationManager Navigation { get; set; }
        [Parameter]
        public int TId { get; set; }
        [Parameter]
        public int eId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainee = await client.GetFromJsonAsync<Trainee>($"{TId}/{eId}");
        }
        protected async Task UpdateTrainee()
        {
            await client.PutAsJsonAsync<Trainee>($"{TId}/{eId}", trainee);
            Navigation.NavigateTo($"traineeindex/{TId}");
        }

    }
}



