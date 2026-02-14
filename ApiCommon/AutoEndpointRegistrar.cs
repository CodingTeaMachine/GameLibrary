using System.Reflection;
using Microsoft.AspNetCore.Routing;

namespace ApiCommon;

public static class AutoEndpointRegistrar
{
	public static void RegisterAllEndpoints(this RouteGroupBuilder app)
	{
		var endpointTypes = AppDomain.CurrentDomain.GetAssemblies()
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
					return [];
				}
			})
			.Where(t => 
				t is not null 
				&& typeof(IEndpointProvider).IsAssignableFrom(t) 
				&& t is { IsInterface: false, IsAbstract: false });

		foreach (var endpointType in endpointTypes)
		{
			if ( Activator.CreateInstance(endpointType!) is IEndpointProvider provider)
			{
				provider.RegisterEndpoints(app);
			}
		}
	}
}