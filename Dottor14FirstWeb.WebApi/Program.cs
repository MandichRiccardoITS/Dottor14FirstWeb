using Dottor14FirstWeb.WebApi.Endpoints;
using Dottor14FirstWeb.WebApi.Services.Actor;
using Dottor14FirstWeb.WebApi.Services.Films;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddScoped<IActorsService, ActorsService>();
//               AddTransient -> se chiedo IActorsService lui mi da
//                               ActorsService
//               AddSingleton -> IActorsService diventa un singleton
//                               quindi viene istanziato ActorsService
//                               una sola volta e sarà sempre quello
//               AddScoped -> se nello stesso scopo ho bisogno più volte
//                            di IActorsService mi viene dato sempre
//                            lo stesso ActorsService

// Questo serve quando devo passare altre informazioni alla classe dal
//     costruttore
// builder.Services.AddScoped<IActorsService>((IServiceProvider services) =>
// {
//     var config = services.GetRequiredService<IConfiguration>();
//     return new ActorsService(config, "Ciao");
// });

// Questo serve a preistanziare la classe all'avvio del server
//     e renderlo singleton per tutto il programma
// IActorsService actorsService = new ActorsService(builder.Configuration);
// builder.Services.AddSingleton<IActorsService>(actorsService);

builder.Services.AddScoped<IFilmsService, FilmsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Dottor14FirstWebApi");
    });
    //app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/", () =>
{
    return "Ciao ITS";
});

app.MapActorsEndpoints();

app.MapGet("/api/films", async (IFilmsService srvc) =>
{
    return TypedResults.Ok(await srvc.GetListAsync());
});

app.MapGet("/api/films/{id:int}", async (int id, IFilmsService srvc) =>
{
    var film = await srvc.GetByIdAsync(id);
    if (film is null) return Results.NotFound();

    return TypedResults.Ok(film);
});

app.Run();