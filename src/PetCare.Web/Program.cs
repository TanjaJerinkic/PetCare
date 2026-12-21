
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;
using PetCare.Web.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<PetCareDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PetCareDbContext>();

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<PetCare.BLL.Interfaces.IKlijentService, PetCare.BLL.Services.KlijentService>();
builder.Services.AddScoped<PetCare.BLL.Interfaces.ILjubimacService, PetCare.BLL.Services.LjubimacService>();
builder.Services.AddScoped<PetCare.BLL.Interfaces.IUslugaService, PetCare.BLL.Services.UslugaService>();
builder.Services.AddScoped<PetCare.BLL.Interfaces.IZaposleniService, PetCare.BLL.Services.ZaposleniService>();
builder.Services.AddScoped<PetCare.BLL.Interfaces.ITerminService, PetCare.BLL.Services.TerminService>();
builder.Services.AddScoped<PetCare.BLL.Interfaces.ITretmanService, PetCare.BLL.Services.TretmanService>();
builder.Services.AddScoped<PetCare.BLL.Interfaces.IPlacanjeService, PetCare.BLL.Services.PlacanjeService>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await IdentitySeed.InitializeAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
