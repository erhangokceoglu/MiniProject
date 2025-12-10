using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MiniProject.BLL.AbstractServices;
using MiniProject.BLL.ConcreteServices;
using MiniProject.BLL.Services;
using MiniProject.DAL.AbstractRepositories;
using MiniProject.DAL.ConcreteRepositories;
using MiniProject.DAL.Data;
namespace MiniProject.API.ServiceCollectionExtensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("MiniDb").ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        return services;
    }

    public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Unit of Work / repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // BLL services
        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<ILiveLessonService, LiveLessonService>();

        // Register Iyzico HttpClient and adapter
        var baseUrl = configuration["IyzicoSettings:BaseUrl"] ?? "https://sandbox-api.iyzipay.com"; // example
        services.AddHttpClient("IyzicoClient", client => client.BaseAddress = new Uri(baseUrl))
                .ConfigureHttpClient((sp, client) =>
                {
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                });

        services.AddScoped<IIyzicoPaymentService>(sp =>
        {
            var httpFactory = sp.GetRequiredService<IHttpClientFactory>();
            var client = httpFactory.CreateClient("IyzicoClient");
            var configuration = sp.GetRequiredService<IConfiguration>();
            return new IyzicoPaymentService(client, configuration);
        });

        return services;
    }
}
