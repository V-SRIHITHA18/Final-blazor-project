using Microsoft.AspNetCore.Components;
using TrainingPortalBlazorApp.Models;

namespace TrainingPortalBlazorApp.Pages
{
    public partial class Home
    {
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("AuthAPI");
            string userName = "srihitha@zelis.com";
            string role = "Admin";
            string secretKey = "I am Bond, James Bond 007, the greatest of all";
            string token = await client.GetStringAsync($"{userName}/{role}/{secretKey}");
            await Session.SetTokenAsync(token);
        }
    }
}

