using DAL.Data;
using DAL.Repository;
using Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Utility
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddDb(this IServiceCollection services, string connectionStr)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionStr));
            services.AddScoped<IDbRepository, DbRepositorySQL>();
            return services;
        }
    }
}
