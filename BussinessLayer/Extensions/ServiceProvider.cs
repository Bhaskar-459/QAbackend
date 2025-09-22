using BussinessLayer.Contracts;
using BussinessLayer.Services;
using BussinessLayer.DTOs;
using DataAccessLayer.Models;

using Microsoft.Extensions.DependencyInjection;

namespace BussinessLayer.Extensions
{
    public static class ServiceProvider
    {
        public static IServiceCollection AddUserServices(this IServiceCollection services)
        {
            services.AddScoped<IUserServices, UserService>();
        services.AddScoped<IThreadServices, ThreadService>();
        services.AddScoped<JWTService>();


        services.AddAutoMapper(cfg =>
        {
            cfg.CreateMap<UserRegistrationDTO, User>();
            cfg.CreateMap<QAThreadDTO, QAThread>();
            cfg.CreateMap<AnswerDTO, Answer>();
            cfg.CreateMap<UserLoginDTO, User>();
        },typeof(ServiceProvider).Assembly);

            return services;
        }
    }
}