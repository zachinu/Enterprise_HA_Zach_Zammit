using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Common.Interfaces;
using DataAccess.Repositories;
using EventFlow.Services.DocumentStorage;
using EventFlow.Services.DocumentGeneration;
using EventFlow.Services.PosterLayouts;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<EventFlowDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IEventRepository, EventDbRepository>();

string documentStorage = builder.Configuration["documentStorage"] ?? "nosave";
if (documentStorage == "hosted")
{
    builder.Services.AddScoped<IDocumentStorage, HostedDocumentStorage>();
}
else
{
    builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
}

builder.Services.AddScoped<EventDocumentFactory>();
builder.Services.AddKeyedScoped<IPosterLayoutStrategy, ProfessionalLayoutStrategy>("professional");
builder.Services.AddKeyedScoped<IPosterLayoutStrategy, MinimalLayoutStrategy>("minimal");
builder.Services.AddKeyedScoped<IPosterLayoutStrategy, ConferenceLayoutStrategy>("conference");
builder.Services.AddScoped<DocumentGenerationService>();

QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
