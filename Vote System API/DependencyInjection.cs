

using Microsoft.EntityFrameworkCore;
using Vote_System_API.Presistence;

namespace Vote_System_API;

public static class DependencyInjection
{
    public static IServiceCollection AddDependecies(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddControllers();


        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services.AddOpenApi();

        //services.AddMapster();

        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(Assembly.GetExecutingAssembly());
        services.AddSingleton<IMapper>(new Mapper(config));

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly()).
                         AddFluentValidationAutoValidation();


        services.AddScoped<IPollService, PollService>();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;

       
    }
}
