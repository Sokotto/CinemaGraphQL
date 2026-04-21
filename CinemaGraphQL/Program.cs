using GraphQLProject.Data;
using GraphQLProject.GraphQL;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CinemaDbContext>(static options =>
  options.UseInMemoryDatabase("CinemaDb"));
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();
var app = builder.Build();
app.UseRouting();

app.MapGraphQL("/graphql");
app.MapGet("/", () => "GraphQL server is running");
app.Run();
