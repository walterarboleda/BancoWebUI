using BancoWebUI.Components;

var builder = WebApplication.CreateBuilder(args);

// En Program.cs del proyecto BancoWebUI
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7139/")
});



