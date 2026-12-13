using Microsoft.EntityFrameworkCore;
using yala.core.Data;
using yala.core.Services;

namespace yala.api.Extensions
{
    public static class ServicesExtensions
    {
        /// <summary>
        /// Add required services.
        /// </summary>
        /// <param name="services">Services.</param>
        /// <param name="configuration">Configuration.</param>
        /// <returns>Services for Fluent configuration.</returns>
        public static IServiceCollection AddRequiredServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("LibraryDb")));

            services.AddHttpClient<IOpenLibraryService, OpenLibraryService>(client =>
            {
                client.BaseAddress = new Uri("https://openlibrary.org/");
            });

            return services;
        }
    }
}
