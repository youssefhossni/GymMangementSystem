using GymMangementSystem.Contexts;
using GymMangementSystem.Respository.Classes;
using GymMangementSystem.Respository.Interface;
using GymMangementSystem.Services.classes;
using GymMangementSystem.Services.Classes;
using GymMangementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Hello
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanRespository, PlanRespository>();
            
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IPlanService,PlanService>();
            builder.Services.AddScoped<IMemberService,MemberService>();
            builder.Services.AddAutoMapper(options =>

            {
                options.AddProfile(new MappingProfile());
            
            
            });
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }
            
            );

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
        }
    }
}
