using BibliotecaFacil.Components;
using BibliotecaFacil.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("BibliotecaConnection")
    ?? throw new InvalidOperationException("A string de conexão 'BibliotecaConnection' não foi encontrada.");

builder.Services.AddDbContextFactory<BibliotecaContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0)))
        .UseSeeding((context, _) => DadosIniciais.Popular(context))
        .UseAsyncSeeding((context, _, cancellationToken) => DadosIniciais.PopularAsync(context, cancellationToken)));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseRequestLocalization("pt-BR");

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
