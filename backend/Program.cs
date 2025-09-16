using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.GraphQL;
using HotChocolate.AspNetCore.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

// Add DB context (SQL Server)
var conn = builder.Configuration.GetConnectionString("DefaultConnection") 
           ?? $"Server={builder.Configuration["SQLSERVER_HOST"] ?? "db"};Database=TodoDb;User Id=sa;Password={builder.Configuration["SA_PASSWORD"] ?? "Your_password123"};TrustServerCertificate=true;";
builder.Services.AddPooledDbContextFactory<TasksDbContext>(options => options.UseSqlServer(conn));

builder.Services.AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddType<TaskItem>()
    .AddInMemorySubscriptions()
    .ModifyRequestOptions(opt => opt.IncludeExceptionDetails = true);

builder.Services.AddCors(p => p.AddPolicy("AllowAll", pb => pb.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseCors("AllowAll");
app.UseWebSockets();
app.MapGraphQL("/graphql");

// Ensure DB migration on startup
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<TasksDbContext>>();
    using var db = factory.CreateDbContext();
    db.Database.Migrate();
}

app.Run();
