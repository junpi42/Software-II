using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Data.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using System.Diagnostics.Metrics;
using Microsoft.Data.SqlClient;

using AppForClothes.API.Data;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
//show definitions of enums as strings
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Add service for managing a sqlserver database that will be managed using ApplicationDBContext
// the connection to the database was defined in appsettings

string? connection2Database = Environment.GetEnvironmentVariable("DBConnection2Use");

// If we are using the Production Environment, then the AZURE DB should be used,
// otherwise the localdb or SQLite should be used
//https://learn.microsoft.com/en-us/aspnet/core/fundamentals/environments?source=recommendations&view=aspnetcore-7.0
switch (connection2Database)
{

    case "AzureSQL":
        ////ALTERNATIVE WITHOUT USERSECRET: you must include:
        ////Password:"ThePasswordYouHaveSetinAZURE";
        ////in the environmentvariable AZURESQL
        builder.Services.AddDbContext<ApplicationDbContext>(opt =>
               opt.UseSqlServer(Environment.GetEnvironmentVariable("AzureSQL")));


        //ALTERNATIVE WITH USERSECRET
        //read the connectionstring to the AzureSQL db from launchsetting
        //var conStrBuilder = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("AzureSQL"));
        ////use the usersecret for not publishing the password using the CLI for storing the DbPasswod:
        ////dotnet user-secrets init
        ////dotnet user-secrets set "DbPassword" "ThePasswordYouHaveSetinAZURE"
        ////use the secret:
        //conStrBuilder.Password = builder.Configuration["DbPassword"];
        //var dbConnection = new SqlConnection(conStrBuilder.ConnectionString);
        //builder.Services.AddDbContext<ApplicationDbContext>(opt =>
        //               opt.UseSqlServer(dbConnection));



        break;
    default:
        //the localdb is used
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        break;
}

//Add Identity services to the container
builder.Services.AddAuthorization();
//Activate Identity APIs 
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.SwaggerDoc("v1",
    new OpenApiInfo
    {
        Title = "AppForClothes.API",
        Version = "v1",
        Description = "This API provides services for renting and purchasing Clothes",
        License = new OpenApiLicense { Name = "MIT License", Url = new Uri("https://opensource.org/license/mit/") },
        Contact = new OpenApiContact { Name = "Software Engineering II Team", Email = "isii@on.uclm.es" },
    });
    //this assign operation names, as the actual names they have
    options.CustomOperationIds(apiDescription =>
    {
        return apiDescription.TryGetMethodInfo(out MethodInfo methodInfo) ? methodInfo.Name : null;
    });
    // options.EnableAnnotations(true, true);
});


var app = builder.Build();

//Map Identity routes
//app.MapIdentityApi<IdentityUser>();

using (var scope = app.Services.CreateScope())
{
    try
    {

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        //it creates the DB in case it does not exist
        //this is used only while developing the system
        if (connection2Database == "SQLite")
            db.Database.EnsureCreated();
        else
            db.Database.Migrate();


        //it sees the database
        SeedData.Initialize(db, scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AppForClothes.API v1");
        //this facilitates to generate unique ids for the operations
        c.DisplayOperationId();
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();