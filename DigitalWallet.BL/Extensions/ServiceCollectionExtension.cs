using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWallet.BL.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static void AddServices( this IServiceCollection services)
        {
            services.AddScoped<CustomerService>();
            services.AddScoped<AccountService>();
            services.AddScoped<TransitionService>();
        }
    }
}
