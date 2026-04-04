using API.Domain.Game.Resolvers;

namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public class ResolveStorefrontHandlerStep(
	ISyncStorefrontHandlerResolver storefrontHandlerResolver, 
	ILogger<ResolveStorefrontHandlerStep> logger
	) : ISyncPipelineStep
{
	public int Order => 1;

	public Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		context.StorefrontHandler = storefrontHandlerResolver.Resolve(context.StorefrontId);
		logger.LogInformation("Resolved StorefrontHandler of type '{StorefrontType}' for StorefrontId: {StorefrontId}", context.StorefrontHandler.GetType().Name,  context.StorefrontId);
		return Task.FromResult(context);
	}
}