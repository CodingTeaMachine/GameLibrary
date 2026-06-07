namespace IGDB.Client.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class IgdbEndpointAttribute(string endpointName) : Attribute
{
	public string EndpointName { get; } = endpointName;
}