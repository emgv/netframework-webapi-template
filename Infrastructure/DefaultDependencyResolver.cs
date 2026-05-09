using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Web.Http.Dependencies;

namespace NetFrameworkWebAPI.Infrastructure
{
    public class DefaultDependencyResolver : IDependencyResolver
    {
        protected IServiceProvider serviceProvider;

        public DefaultDependencyResolver(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public object GetService(Type serviceType) => serviceProvider.GetService(serviceType);

        public IEnumerable<object> GetServices(Type serviceType) => serviceProvider.GetServices(serviceType);

        public IDependencyScope BeginScope() => new DefaultDependencyResolver(serviceProvider.CreateScope().ServiceProvider);

        public void Dispose() { /* Dispose logic if needed */ }
    }
}