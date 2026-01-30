
using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Data;
using Plural_Health_Project_.Helpers;
using Plural_Health_Project_.IService;
using Plural_Health_Project_.Service;
using System;

namespace Plural_Health_Project_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddScoped<IAppointmentsService, AppointmentsService>();

            builder.Services.AddScoped<IInvoiceService, InvoiceService>();

            builder.Services.AddScoped<IPatientService, PatientService>();

            builder.Services.AddScoped<IClinicService, ClinicService>();

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                 options.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<ApplicationDbContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString
                ("DefaultConnection"))      );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
