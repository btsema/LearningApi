using Academy.Application.Interfaces;
using Academy.Infrastructure.Options;
using Academy.Infrastructure.Services;
using Polly;
using Polly.Extensions.Http;

namespace Academy.Api.Extensions;

public static class HttpClientExtensions
{
    public static IServiceCollection AddResilientHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MetergramOptions>(configuration.GetSection(MetergramOptions.SectionName));

        services.AddHttpClient<ICourseSyncService, CourseSyncService>()
            .AddPolicyHandler(HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
                ));

        return services;
    }
}
