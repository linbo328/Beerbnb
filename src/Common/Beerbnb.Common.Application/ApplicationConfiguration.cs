using System.Reflection;
using Beerbnb.Common.Application.Behaviors;
using Beerbnb.Common.Application.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Beerbnb.Common.Application;

public static class ApplicationConfiguration
{
    public static IServiceCollection AddApplication(this IServiceCollection services, Assembly[] moduleAssemblies)
    {
        services.Scan(scan => scan.FromAssemblies(moduleAssemblies)
            .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<,>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());
        
        if (services.Any(serviceDescriptor =>
                serviceDescriptor.ServiceType.IsGenericType &&
                serviceDescriptor.ServiceType.GetGenericTypeDefinition() == typeof(ICommandHandler<,>)))
        {
            services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationDecorator.CommandHandler<,>));
            services.Decorate(typeof(ICommandHandler<,>), typeof(LoggingDecorator.CommandHandler<,>));
            services.Decorate(typeof(ICommandHandler<,>), typeof(ExceptionHandlingDecorator.CommandHandler<,>));
        }

        if (services.Any(serviceDescriptor =>
                serviceDescriptor.ServiceType.IsGenericType &&
                serviceDescriptor.ServiceType.GetGenericTypeDefinition() == typeof(ICommandHandler<>)))
        {
            services.Decorate(typeof(ICommandHandler<>), typeof(ValidationDecorator.CommandHandler<>));
            services.Decorate(typeof(ICommandHandler<>), typeof(LoggingDecorator.CommandHandler<>));
            services.Decorate(typeof(ICommandHandler<>), typeof(ExceptionHandlingDecorator.CommandHandler<>));
        }

        if (services.Any(serviceDescriptor =>
                serviceDescriptor.ServiceType.IsGenericType &&
                serviceDescriptor.ServiceType.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)))
        {
            services.Decorate(typeof(IQueryHandler<,>), typeof(LoggingDecorator.QueryHandler<,>));
            services.Decorate(typeof(IQueryHandler<,>), typeof(ExceptionHandlingDecorator.QueryHandler<,>));
        }

        services.AddValidatorsFromAssemblies(moduleAssemblies, includeInternalTypes: true);
        
        return services;
    }
}
