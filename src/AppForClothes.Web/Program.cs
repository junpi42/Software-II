using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AppForClothes.Web.Components;
using AppForClothes.Web.Components.Account;
using AppForClothes.Web.Data;
using Microsoft.Data.Sqlite;
using AppForClothes.Web.API;
using AppForClothes.Web.Components.Pages.Orders;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Components.Server;
using AppForClothes.Web;




var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<OrderStateContainer>();
builder.Services.AddSingleton<RestockStateContainer>();


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
//builder.Services.AddScoped<MembershipStateContainer>();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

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
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

//the environment variable is defined in Properties\launchsettings.json
builder.Services.AddScoped<AppForClochesAPIclient>(sp =>
        new AppForClochesAPIclient(Environment.GetEnvironmentVariable("AppForClothes_API"), new HttpClient())
    );
builder.Services.Configure<CircuitOptions>(options =>
{
    options.DetailedErrors = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "text/plain";

        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionHandlerPathFeature?.Error != null)
        {
            var ex = exceptionHandlerPathFeature.Error;
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            await context.Response.WriteAsync("An unhandled error occurred on the server.");
        }
    });
});


app.Run();
