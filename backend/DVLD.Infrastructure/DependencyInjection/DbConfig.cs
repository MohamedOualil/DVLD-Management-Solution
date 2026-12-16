using DVLD.Application.Abstractions;
using DVLD.Application.Abstractions.Authentication;
using DVLD.Application.Abstractions.Interfaces;
using DVLD.Application.Abstractions.Storage;
using DVLD.Domain.Common;
using DVLD.Domain.Interfaces;
using DVLD.Infrastructure.Authentication;
using DVLD.Infrastructure.Data;
using DVLD.Infrastructure.Repositorys;
using DVLD.Infrastructure.Services;
using DVLD.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DVLD.Infrastructure.DependencyInjection
{
    public static class DbConfig
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' is missing or empty.");

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

            // Repositories
            services.AddScoped<IPersonRepository, PersonRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IApplicationTypesRepository, ApplicationTypesRepositorys>();
            services.AddScoped<IApplicationsRepository, ApplicationsRepository>();
            services.AddScoped<ILicenseClassesRepository, LicenseClassesRepository>();
            services.AddScoped<IDriverRepository, DriverRepository>();
            services.AddScoped<ILicenseRepository, DrivingLicenseRepository>();
            services.AddScoped<IDetainedLicenseRepository, DetainedLicenseRepository>();
            services.AddScoped<ILocalDrivingLicenseApplicationRepository, LocalDrivingLicenseApplicationRepository>();
            services.AddScoped<ITestAppointmentRepository, TestAppointmentRepository>();
            services.AddScoped<ITestTypesRepository, TestTypesRepository>();
            services.AddScoped<ITestRepository, TestRepository>();
            services.AddScoped<IInternationalLicenseRepository, InternationalLicenseRepository>();
            services.AddScoped<IUserSessionRepository, UserSessionRepository>();

            // Services
            services.AddMemoryCache();
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddSingleton<IJwtProvider, JwtProvider>();
            services.AddSingleton<IUserAccessInvalidator, MemoryUserAccessInvalidator>();

            services.Configure<BlobStorageOptions>(options =>
            {
                var section = configuration.GetSection(BlobStorageOptions.SectionName);
                options.ConnectionString = section[nameof(BlobStorageOptions.ConnectionString)] ?? string.Empty;
                options.ServiceUri = section[nameof(BlobStorageOptions.ServiceUri)] ?? string.Empty;
                string? containerName = section[nameof(BlobStorageOptions.ContainerName)];
                if (!string.IsNullOrWhiteSpace(containerName))
                    options.ContainerName = containerName;
            });
            services.AddSingleton<IFileStorageService, AzureBlobStorageService>();

            // UnitOfWork
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

            return services;
        }
    }
}
