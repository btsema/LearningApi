using Academy.Application.Interfaces;
using Academy.Application.Mappings;
using Academy.Application.Services;
using Academy.Application.Validators;
using Academy.Infrastructure.Services;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace Academy.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // AutoMapper
        services.AddAutoMapper(typeof(MappingProfile));

        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<ApplicationRequestValidator>();
        services.AddFluentValidationAutoValidation();

        // Application Services
        services.AddScoped<ICourseReadService, CourseReadService>();
        services.AddScoped<IApplicationService, ApplicationService>();
        services.AddScoped<ICourseSyncService, CourseSyncService>();

        return services;
    }
}
