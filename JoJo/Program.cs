using FluentValidation;
using FluentValidation.AspNetCore;
using JoJo.Data;
using JoJo.Services;
using JoJo.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddValidatorsFromAssemblyContaining<CharacterValidator>();

builder.Services.AddFluentValidationAutoValidation(config =>
{
    config.DisableDataAnnotationsValidation = true;
});

builder.Services.AddSingleton<IRepository, InMemoryRepository>();
builder.Services.AddTransient<CharacterService>();
builder.Services.AddTransient<VillainService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();