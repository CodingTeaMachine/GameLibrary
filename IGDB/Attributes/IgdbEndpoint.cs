namespace IGDB.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class IgdbEndpoint(string endpointName) : Attribute
{
	public string EndpointName { get; } = endpointName;
}