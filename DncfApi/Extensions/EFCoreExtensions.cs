using DncfApi.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace DncfApi.Extensions
{
    public static class EFCoreExtensions
    {
        public static IServiceCollection InjectDBContext(this IServiceCollection services, IConfiguration config)
        {
            services.AddMemoryCache();

            services.AddDbContext<DncfDataContext>(options => options.UseSqlServer(config.GetConnectionString("DncfConnection")));
            services.AddDbContext<DncfDataContext>(ServiceLifetime.Transient);
            services.AddHttpContextAccessor();
            //services.AddTransient(x => new BlobServiceClient(config.GetConnectionString("AzureBlobStorage")));
            //services.AddTransient(x => new BlobServiceClient(builder.Configuration["AzureBlobStorage:Values:BlobStorageConnectionString"]));

            //services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            //services.AddTransient<IService, Service>();


            return services;
        }
    }
}
