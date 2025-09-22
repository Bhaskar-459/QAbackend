namespace DataAccessLayer.Extensions;
using DataAccessLayer.Data;

using DataAccessLayer.Contracts;
using Microsoft.Extensions.DependencyInjection;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;

public static class ServiceProvider
{
    public static void AddDbContext(this IServiceCollection services , string connectionString)
    {
        services.AddDbContext<QADbContext>(options =>
            options.UseSqlServer(connectionString));
    }
    public static void AddDataServices(this IServiceCollection services)
    {
        services.AddScoped<IUserRepo, UserRepo>();
        services.AddScoped<IQAThreadRepo, QAThreadRepo>();
    }
}



