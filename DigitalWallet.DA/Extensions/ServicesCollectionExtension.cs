using DigitalWallet.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWallet.DA.Extensions
{
    public static class ServicesCollectionExtension
    {
        public static void AddDataAccess ( this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DbConnection");
            services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connectionString));
            services.AddScoped<CustomerDA>();
            services.AddScoped<AccountDA>();
            services.AddScoped<TransitionDA>();
        }
    }
}
