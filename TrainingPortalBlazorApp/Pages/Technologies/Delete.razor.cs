using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorApp.Models;


namespace TrainingPortalBlazorApp.Pages.Technologies
{
    [Authorize]
    public partial class Delete
    {
        [Parameter]
        public int techid { get; set; }
        public Technology technology { get; set; } = new Technology();
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public NavigationManager NavManager { get; set; }
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TechAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            technology = await client.GetFromJsonAsync<Technology>(techid.ToString());
        }
        private async Task DeleteTechnology()
        {
            await client.DeleteAsync(techid.ToString());
            NavManager.NavigateTo("/technologies");
        }
    }
}

