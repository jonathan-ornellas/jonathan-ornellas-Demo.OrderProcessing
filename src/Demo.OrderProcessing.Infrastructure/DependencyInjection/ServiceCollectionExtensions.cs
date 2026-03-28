using Demo.OrderProcessing.Application.Ports;
using Demo.OrderProcessing.Application.UseCases;
using Demo.OrderProcessing.Application.Validators;
using Demo.OrderProcessing.Domain.Ports;
using Demo.OrderProcessing.Domain.Services;
using Demo.OrderProcessing.Infrastructure.Persistence;
using Demo.OrderProcessing.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.OrderProcessing.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var useReformTax = configuration.GetValue<bool>("FeatureFlags:UseReformTaxCalculation");

        if (useReformTax)
            services.AddSingleton<ITaxCalculationStrategy, ReformTaxCalculation>();
        else
            services.AddSingleton<ITaxCalculationStrategy, CurrentTaxCalculation>();

        services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();

        services.AddScoped<ICreateOrderUseCase, CreateOrderUseCase>();
        services.AddScoped<IGetOrderByIdUseCase, GetOrderByIdUseCase>();
        services.AddScoped<IListOrdersByStatusUseCase, ListOrdersByStatusUseCase>();

        return services;
    }
}
