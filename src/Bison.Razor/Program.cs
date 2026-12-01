using Bison.Core.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Entities;
using Bison.Infrastructure.EFCore;
using Bison.Core.IRepositories;
using Bison.Infrastructure.Repositories;
using Bison.Core.Services;
using Bison.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
var dbPath = Environment.GetEnvironmentVariable("BISONDBPATH") ??
             Path.Combine(Path.GetTempPath(), "bison.db");

builder.Services.AddDefaultIdentity<Author>(Options =>
    {
        Options.SignIn.RequireConfirmedAccount = true;
        // Users log in by email, so no two users may share one
        Options.User.RequireUniqueEmail = true;
        
        // To make sure the Definition is done is met,
        // we have to make sure the passwords 123456 and password are valid.
        // The following options makes sure of this
        Options.Password.RequireDigit = false;
        Options.Password.RequireNonAlphanumeric = false;
        Options.Password.RequireLowercase = false;
        Options.Password.RequireUppercase = false;
    }).AddEntityFrameworkStores<BisonDBContext>();

    var gitHubClientId = builder.Configuration["Authentication:GitHub:ClientId"];
    var gitHubClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"];

    var authentication = builder.Services.AddAuthentication();
    if (!string.IsNullOrEmpty(gitHubClientId) && !string.IsNullOrEmpty(gitHubClientSecret)) 
    {
        authentication.AddGitHub(options => 
        {
        options.ClientId = gitHubClientId;
        options.ClientSecret = gitHubClientSecret;
        });
    }

// Add services to the container.
builder.Services.AddRazorPages();
dbPath = Path.GetFullPath(dbPath);
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<BisonDBContext>(options => options.UseSqlite(connectionString));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IObservationRepository, ObservationRepository>();
builder.Services.AddScoped<IUserDataRepository, UserDataRepository>();

builder.Services.AddScoped<IObservationService, ObservationService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IProposalService, ProposalService>();
builder.Services.AddScoped<IObservationFilterService, ObservationFilterService>();
builder.Services.AddScoped<ITaxonService, TaxonService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IUserDataService, UserdataService>();




var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    using var context = scope.ServiceProvider.GetRequiredService<BisonDBContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    logger.LogInformation("DB connection: {c}", context.Database.GetConnectionString());
    logger.LogInformation("Known migrations: {m}", string.Join(", ", context.Database.GetMigrations()));
    logger.LogInformation("Applied migrations: {m}", string.Join(", ", context.Database.GetAppliedMigrations()));
    logger.LogInformation("Pending migrations: {m}", string.Join(", ", context.Database.GetPendingMigrations()));
    
    context.Database.Migrate();
    DbInitializer.SeedDatabase(context);

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Author>>();
    await DbInitializer.SeedLoginUsersAsync(userManager);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/obs"));
app.MapRazorPages();

app.Run();
