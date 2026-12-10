using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentLedger.Application.Interfaces;
using PaymentLedger.Application.Services;
using PaymentLedger.Domain.Interfaces;
using PaymentLedger.Infrastructure.Auth;
using PaymentLedger.Infrastructure.Persistence;
using PaymentLedger.Infrastructure.Repositories;

namespace PaymentLedger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentLedger(this IServiceCollection services, IConfiguration config)
    {
        var connStr = config.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(connStr))
        {
            services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connStr));
        }
        else
        {
            services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("PaymentLedgerDb"));
        }

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
