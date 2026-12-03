
using DncfApi.Data.Context;
using DncfApi.Extensions;
using Microsoft.EntityFrameworkCore;

namespace DncfApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            /*
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services
                            //.AddSwaggerExplorer()
                            .InjectDBContext(builder.Configuration);
                            //.AddAppConfig(builder.Configuration)
                            //.AddCORSPolicy()
                            //.AddIdentityAuth(builder.Configuration)
                            //.AddControllersWithLoopIgnore();

            var app = builder.Build();

            //app.ConfigureSwaggerExplorer()
            //    .ConfigureCORS()
            //    .GlobalErrorHandler()
            //    .AddIdentityAuthMiddlewares()
            //    .AddMapControllers();

            app.Run();
            */


            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<DncfDataContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DncfConnection")));
            //builder.Services.AddDbContext<DncfDataContext>(options => options.UseSqlServer(builder.Configuration["ConnectionStrings:DncfConnection"]));

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();
            

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();


        }
    }
}
