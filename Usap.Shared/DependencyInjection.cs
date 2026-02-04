using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Usap.Shared.Data;
using Usap.Shared.Interface;
using UsapV2.Shared.Interface;

namespace Usap.Shared
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSharedService(this IServiceCollection service,IConfiguration configuration)
        {
            service.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
            service.AddScoped<IRespository, Usap.Shared.Respository.Respository>();
            service.AddScoped<IUserHub, UserHub>();
            return service;
        }
    }
}
