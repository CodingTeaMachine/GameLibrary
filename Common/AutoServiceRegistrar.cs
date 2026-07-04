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

		using var bootstrapProvider = registry.BuildServiceProvider();

		var registries = serviceRegistryTypes
			.Select(t => CreateRegistry(t!, bootstrapProvider))
			.Where(r => r != null)
			.OrderBy(r => r!.Order)
			.ToList();

		foreach (var serviceRegistry in registries)
		{
			serviceRegistry!.RegisterServices(registry);
		}
	}

	private static IServiceRegistry? CreateRegistry(Type type, IServiceProvider provider)
	{
		try
		{
			// Resolves the "best" constructor: uses DI for params it can satisfy,
			// falls back to parameterless if nothing else fits.
			return ActivatorUtilities.CreateInstance(provider, type) as IServiceRegistry;
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Warning: Could not construct service registry {type.FullName}: {ex.Message}");
			return null;
		}
	}
}