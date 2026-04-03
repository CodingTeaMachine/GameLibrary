namespace API.Domain.Storefront.Mappers;

public interface IStorefrontIdToIgdbStorefrontMapper
{
	long Map(long storefrontId);
	public long MapReverse(long externalGameSourceId);
}