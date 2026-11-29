using exam_system.Domain.Entities.Identity;
using exam_system.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString =
         configuration.GetConnectionString("DefaultConnection");

        

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services
    .AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
        services.AddDataProtection();
        return services;
    }
}
