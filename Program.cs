var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Serve index.html from wwwroot
app.UseDefaultFiles();

// Serve CSS, JS, images, and assets from wwwroot
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Keep MVC controllers working
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

// Important for Lovable / React routes
app.MapFallbackToFile("index.html");

app.Run();