using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace ProjectSetup.Shared.Modules.Common.Startups.Extensions
{
    /// <summary>Finds and instantiates every module startup (I*Startup) in the loaded assemblies.</summary>
    internal static class ModuleLoader
    {
        public static IEnumerable<TStartup> Discover<TStartup>(IConfiguration configuration) where TStartup : class
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Append(Assembly.GetEntryAssembly())
                .Where(a => a is not null)
                .Distinct();

            return assemblies
                .SelectMany(a => GetLoadableTypes(a!))
                .Where(t => typeof(TStartup).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract)
                .OrderBy(t => t.FullName, StringComparer.Ordinal)
                .Select(t => (TStartup)Activator.CreateInstance(t, configuration)!)
                .ToList();
        }

        private static Type[] GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(t => t != null).ToArray()!;  // Handle partially loaded assemblies
            }
        }
    }
}
