using GraphQLExample.GraphQL._1.Types;
using GraphQLExample.GraphQL._2.Queries;
using GraphQLExample.GraphQL._3.Mutations;
using GraphQLExample.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add services to the container.

builder.Services.AddGraphQLServer()
    .AddQueryType<BookQuery>()
    .AddMutationType<BookMutation>();


var app = builder.Build();

app.MapGraphQL();

app.Run();
