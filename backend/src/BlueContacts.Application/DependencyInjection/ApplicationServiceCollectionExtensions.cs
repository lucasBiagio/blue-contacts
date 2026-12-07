using BlueContacts.Application.Contacts;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BlueContacts.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining(typeof(ApplicationServiceCollectionExtensions));
        services.AddScoped<IContactService, ContactService>();

        return services;
    }
}
