using API.Domain.Game.Handlers.Sync;

namespace API.Domain.Game.Resolvers;

public interface ISyncStorefrontHandlerResolver
{
	ISyncStorefrontHandler Resolve(long storefrontId);
}