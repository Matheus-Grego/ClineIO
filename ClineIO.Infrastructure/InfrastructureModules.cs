using System.Text;
using ClineIO.Core.Entities;
using ClineIO.Infrastructure.Auth;
using ClineIO.Core.Repositories;
using ClineIO.Infrastructure.GoogleCalendar;
using ClineIO.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClineIO.Infrastructure;

public static class InfrastructureModules
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRepositories()
            .AddCalendarService()
            .AddAuth(configuration);
        return services;
    }

    public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
                          ?? throw new InvalidOperationException("Seção 'Jwt' não configurada.");

        if (Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
            throw new InvalidOperationException("Jwt:Key precisa ter pelo menos 32 bytes (256 bits).");

        services.AddSingleton(jwtSettings);
        services.AddSingleton<IAuthService, AuthService>();
        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IProfessionalRepository, ProfessionalRepository>();
        services.AddScoped<ITenentRepository, TenentRepository>();
        services.AddScoped<IMedicalServiceRepository, MedicalServiceRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        return services;
    }

    public static IServiceCollection AddCalendarService(this IServiceCollection services)
    {
        services.AddScoped<IGoogleCalendarService, GoogleCalendarService>();
        return services;
    }
    
}