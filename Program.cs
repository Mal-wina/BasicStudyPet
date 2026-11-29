using BasicStudyPet.DAL;
using BasicStudyPet.Services;
using Microsoft.EntityFrameworkCore;
using BasicStudyPet.DAL.Repositories;
using Serilog;
using Serilog.Events; // Required for LogEventLevel
using Microsoft.AspNetCore.Identity;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddDbContext<StudyPetDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration["ConnectionStrings:StudyPetDbContextConnection"]);

    // Harmless on a fresh database, so we hide this specific warning.
    options.ConfigureWarnings(w =>
        w.Ignore(RelationalEventId.NonTransactionalMigrationOperationWarning));
});


builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // disabled email confirmation for easy testing
}).AddRoles<IdentityRole>()
.AddEntityFrameworkStores<StudyPetDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<QuestService>();

builder.Services.AddSerilog((services, LoggerConfiguration) =>
{
    LoggerConfiguration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .WriteTo.Console()
        .WriteTo.File($"Logs/app_{DateTime.Now:yyyyMMdd_HHmmss}.log")
        //Filter out Information-level EF database execution logs
        .Filter.ByExcluding(e => e.Properties.TryGetValue("SourceContext", out var value) &&
                                e.Level == LogEventLevel.Information &&
                                e.MessageTemplate.Text.Contains("Executed DbCommand"));
});

builder.Services.AddScoped<AchievementService>();
builder.Services.AddScoped<IPetRepository, PetRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
builder.Services.AddScoped<ILeaderboardRepository, LeaderboardRepository>();
builder.Services.AddScoped<IModuleTaskRepository, ModuleTaskRepository>();
builder.Services.AddScoped<ITaskAttemptLogRepository, TaskAttemptLogRepository>();
builder.Services.AddScoped<IAchievementRepository, AchievementRepository>();
builder.Services.AddScoped<IQuestRepository, QuestRepository>();


builder.Services.AddScoped<StreakService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // Apply any pending EF migrations so everyone's local database matches the model.
    await services.GetRequiredService<StudyPetDbContext>().Database.MigrateAsync();

    await DbSeeder.SeedAsync(services.GetRequiredService<StudyPetDbContext>());
    await IdentitySeeder.SeedAsync(
        services.GetRequiredService<UserManager<User>>(),
        services.GetRequiredService<RoleManager<IdentityRole>>());
}

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
