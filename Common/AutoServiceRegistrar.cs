using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Common;

public static class AutoServiceRegistrar
{
	public static void RegisterAllServices(this IServiceCollection registry, params Assembly[] assemblies)
	{
		var serviceRegistryTypes = assemblies
			.SelectMany(assembly =>
			{
				try
				{
					return assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					Console.WriteLine(
						$"Warning: Could not load all types from assembly {assembly.FullName}: {ex.Message}");
					return ex.Types.Where(t => t != null)!;
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Warning: Could not load assembly {assembly.FullName}: {ex.Message}");
					return Array.Empty<Type>();
				}
			})
			.Where(t => 
				t is not null && 
				typeof(IServiceRegistry).IsAssignableFrom(t) && 
				t is { IsInterface: false, IsAbstract: false });
		
		var registries = serviceRegistryTypes
			.Select(t => Activator.CreateInstance(t!) as IServiceRegistry)
			.Where(r => r != null)
			.OrderBy(r => r!.Order);

		foreach (var serviceRegistry in registries)
		{
			serviceRegistry!.RegisterServices(registry);
		}
	}
}