using API.Domain.Game.Handlers.Sync;

namespace API.Domain.Game.Resolvers;

public class SyncStorefrontHandlerResolver(IEnumerable<ISyncStorefrontHandler> handlers) : ISyncStorefrontHandlerResolver
{
	private readonly Dictionary<long, ISyncStorefrontHandler> _handlers =
		handlers.ToDictionary(h => h.StorefrontId);
	
	public ISyncStorefrontHandler Resolve(long storefrontId) =>
		_handlers.TryGetValue(storefrontId, out var handler)
			? handler
			: throw new InvalidOperationException($"No handler registered for storefront: {storefrontId}");

}