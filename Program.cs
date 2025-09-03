using CQRS.FrameWork;
using Customer.Contracts;
using Customer.QueryHandler;
using Microsoft.EntityFrameworkCore;
using Respositories;
using Respositories.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(ICustomerRepo).Assembly,
    typeof(CustomerQueryHandler).Assembly,
    typeof(CustomerQuery).Assembly,    
    typeof(ResultOf).Assembly


    ));
builder.Services.AddScoped<ICustomerRepo, CustomerRepository>();
builder.Services.AddDbContext<NorthWindContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.
builder.Services.AddControllersWithViews();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
