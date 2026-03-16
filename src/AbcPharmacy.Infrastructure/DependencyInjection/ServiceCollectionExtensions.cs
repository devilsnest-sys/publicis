using AbcPharmacy.Application.Interfaces;
using AbcPharmacy.Application.Services;
using AbcPharmacy.Domain.Repositories;
using AbcPharmacy.Infrastructure.Persistence;
using AbcPharmacy.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AbcPharmacy.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string jsonFilePath)
    {
        services.AddDbContext<PharmacyDbContext>(options => options.UseInMemoryDatabase("AbcPharmacy"));
        services.AddSingleton(new JsonPharmacyStore(jsonFilePath));
        services.AddScoped<IMedicineRepository, MedicineRepository>();
        services.AddScoped<ISaleRecordRepository, SaleRecordRepository>();
        services.AddScoped<IMedicineService, MedicineService>();
        return services;
    }
}
