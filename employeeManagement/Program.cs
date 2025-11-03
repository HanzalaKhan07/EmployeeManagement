using employeeManagement.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// 👇 Register your dependency here (this replaces ConfigureServices)
builder.Services.AddSingleton<IEmployeeRepository, MockEmployeeRepository>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();

//// 👇 fallback middleware
//app.Run(async context =>
//{
//    await context.Response.WriteAsync("Hello World!");
//});

