using GraphQLProject.Server.Data;
using GraphQLProject.Server.GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CinemaDbContext>(opt =>
    opt.UseInMemoryDatabase("CinemaDB"));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
    SeedData.Init(db);
}

app.MapGraphQL();

app.Run();
