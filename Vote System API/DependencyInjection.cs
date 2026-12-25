

namespace Vote_System_API;

public static class DependencyInjection
{
    public static IServiceCollection AddDependecies(this IServiceCollection services)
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

        return services;

    }
}
