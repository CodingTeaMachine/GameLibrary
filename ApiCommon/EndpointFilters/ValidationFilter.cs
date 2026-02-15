using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace ApiCommon.EndpointFilters;

public class ValidationFilter<TValidator>(TValidator validator) : IEndpointFilter where TValidator : IValidator
{
	public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
	{
		var requestType = validator.GetType().BaseType!.GenericTypeArguments[0];

		var request = context.Arguments.FirstOrDefault(a => a != null && requestType.IsInstanceOfType(a));

		if (request == null)
		{
			return await next(context);
		}
		
		var validateAsyncMethod = typeof(IValidator<>)
			.MakeGenericType(requestType)
			.GetMethod("ValidateAsync")!;
		
		var result = await (Task<FluentValidation.Results.ValidationResult>) validateAsyncMethod.Invoke(validator, [request, context.HttpContext.RequestAborted])!;
		
		if (!result.IsValid)
		{
			return TypedResults.ValidationProblem(result.ToDictionary());
		}
		
		return await next(context);
	}
}