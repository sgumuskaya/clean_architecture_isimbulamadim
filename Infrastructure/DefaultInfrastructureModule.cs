using Autofac;
using Core.BaseInterfaces;
using Infrastructure.Behavior;
using Infrastructure.Clients;
using MediatR;
using MediatR.Pipeline;
using System.Reflection;
//using Infrastructure.Documents;
//using Infrastructure.FileStorage;
using Module = Autofac.Module;

namespace Infrastructure;

public class DefaultInfrastructureModule : Module
{
    private readonly bool _isDevelopment;
    private readonly List<Assembly> _assemblies = new();

    public DefaultInfrastructureModule(bool isDevelopment, Assembly? callingAssembly = default)
    {
        _isDevelopment = isDevelopment;
        var repositoryAssembly = Assembly.GetAssembly(typeof(Repository));

        if (repositoryAssembly != null)
        {
            _assemblies.Add(repositoryAssembly);
        }

        if (callingAssembly != null)
        {
            _assemblies.Add(callingAssembly);
        }
    }

    protected override void Load(ContainerBuilder builder)
    {
        if (_isDevelopment)
        {
            RegisterDevelopmentOnlyDependencies(builder);
        }
        else
        {
            RegisterProductionOnlyDependencies(builder);
        }
        RegisterCommonDependencies(builder);
    }

    private void RegisterCommonDependencies(ContainerBuilder builder)
    {
        builder.RegisterType<Repository>().As<IRepository>()
            .InstancePerLifetimeScope();

        builder
            .RegisterType<Mediator>()
            .As<IMediator>()
            .InstancePerLifetimeScope();

        var openTypes = new[]
        {
            typeof(IRequestHandler<,>),
            typeof(IRequestHandler<>),
            typeof(IRequestExceptionHandler<,,>),
            typeof(IRequestExceptionAction<,>),
            typeof(INotificationHandler<>),
            //typeof(IRestClient<>),
            //typeof(IFileRepository<>)
        };

        foreach (var openType in openTypes)
        {
            builder
                .RegisterAssemblyTypes(_assemblies.ToArray())
                .AsClosedTypesOf(openType)
                .AsImplementedInterfaces();
        }

        //builder.RegisterGeneric(typeof(LoggingBehavior<,>))
        //    .As(typeof(IPipelineBehavior<,>))
        //    .InstancePerLifetimeScope();

        //builder.RegisterType<DocumentTemplateLoader>()
        //    .As<IDocumentTemplateLoader>()
        //    .SingleInstance();
    }

    private void RegisterDevelopmentOnlyDependencies(ContainerBuilder builder)
    {
        // TODO: Add development only services
    }

    private void RegisterProductionOnlyDependencies(ContainerBuilder builder)
    {
        // TODO: Add production only services
    }

}