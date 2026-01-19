using Academy.Infrastructure.Jobs;
using Quartz;

namespace Academy.Api.Extensions;

public static class QuartzExtensions
{
    public static IServiceCollection AddQuartzJobs(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddQuartz(q =>
        {
            // Define Job Key
            var jobKey = new JobKey("SyncExternalCoursesJob");

            // Register the job
            q.AddJob<SyncExternalCoursesJob>(opts => opts.WithIdentity(jobKey));

            // Register the trigger
            q.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity("SyncExternalCoursesJob-trigger")
                .WithCronSchedule(configuration["Quartz:SyncCron"] ?? "0 0 0 * * ?") // Default: daily at midnight
            );
        });

        // Ensure QuartzHostedService starts the jobs
        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
