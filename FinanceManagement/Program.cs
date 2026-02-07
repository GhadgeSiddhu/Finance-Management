using FinanceManagement.Data;
using FinanceManagement.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

            builder.Services.AddDbContext<FinanceDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("FinanceConStr")));

            builder.Services.AddScoped<ICategory, CategoryDAL>();
            builder.Services.AddScoped<ITransaction, TransactionDAL>();
            builder.Services.AddScoped<TransactionDAL>();

            builder.Services.AddSession();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Dashboard}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
