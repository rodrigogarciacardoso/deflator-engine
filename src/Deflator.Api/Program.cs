using Deflator.Domain.Interfaces;
using Deflator.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<RegraRepository>();

// registrar resolver
builder.Services.AddSingleton<DictionaryRuleResolver>();
builder.Services.AddSingleton<IRuleResolver>(sp =>
    sp.GetRequiredService<DictionaryRuleResolver>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await CarregarSnapshotInicial(app);

app.Run();

static async Task CarregarSnapshotInicial(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var repo = scope.ServiceProvider.GetRequiredService<RegraRepository>();
    var resolver = scope.ServiceProvider.GetRequiredService<DictionaryRuleResolver>();

    var regras = await repo.BuscarAtivas();

    resolver.AtualizarSnapshot(regras);
}