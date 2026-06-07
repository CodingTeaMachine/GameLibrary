using IGDB.Client.Models.ConstantTables;

namespace API.Domain.Storefront.Mappers;

public class StorefrontIdToIgdbStorefrontMapper : IStorefrontIdToIgdbStorefrontMapper
{
	public long Map(long storefrontId)
	{
		return storefrontId switch
		{
			Storefronts.Steam => ExternalGameSourceConst.Steam.Id,
			Storefronts.GiantBomb => ExternalGameSourceConst.GiantBomb.Id,
			Storefronts.Gog => ExternalGameSourceConst.Gog.Id,
			Storefronts.Youtube => ExternalGameSourceConst.Youtube.Id,
			Storefronts.Microsoft => ExternalGameSourceConst.Microsoft.Id,
			Storefronts.Apple => ExternalGameSourceConst.Apple.Id,
			Storefronts.Twitch => ExternalGameSourceConst.Twitch.Id,
			Storefronts.Android => ExternalGameSourceConst.Android.Id,
			Storefronts.Amazon => ExternalGameSourceConst.Amazon.Id,
			Storefronts.AmazonLuna => ExternalGameSourceConst.AmazonLuna.Id,
			Storefronts.AmazonAdg => ExternalGameSourceConst.AmazonAdg.Id,
			Storefronts.EpicGamesStore => ExternalGameSourceConst.EpicGamesStore.Id,
			Storefronts.Oculus => ExternalGameSourceConst.Oculus.Id,
			Storefronts.Utomik => ExternalGameSourceConst.Utomik.Id,
			Storefronts.Itchio => ExternalGameSourceConst.Itchio.Id,
			Storefronts.XboxMarketplace => ExternalGameSourceConst.XboxMarketplace.Id,
			Storefronts.Kartridge => ExternalGameSourceConst.Kartridge.Id,
			Storefronts.PlaystationStore => ExternalGameSourceConst.PlaystationStoreUs.Id,
			Storefronts.FocusEntertainment => ExternalGameSourceConst.FocusEntertainment.Id,
			Storefronts.XboxGamePassUltimateCloud => ExternalGameSourceConst.XboxGamePassUltimateCloud.Id,
			Storefronts.GameJolt => ExternalGameSourceConst.GameJolt.Id,
			Storefronts.Igdb => ExternalGameSourceConst.Igdb.Id,
			_ => throw new InvalidOperationException("Unrecognised storefront")
		};
	}

	public long MapReverse(long externalGameSourceId)
	{
		return externalGameSourceId switch
		{
			var x when x == ExternalGameSourceConst.Steam.Id => Storefronts.Steam,
			var x when x == ExternalGameSourceConst.GiantBomb.Id => Storefronts.GiantBomb,
			var x when x == ExternalGameSourceConst.Gog.Id => Storefronts.Gog,
			var x when x == ExternalGameSourceConst.Youtube.Id => Storefronts.Youtube,
			var x when x == ExternalGameSourceConst.Microsoft.Id => Storefronts.Microsoft,
			var x when x == ExternalGameSourceConst.Apple.Id => Storefronts.Apple,
			var x when x == ExternalGameSourceConst.Twitch.Id => Storefronts.Twitch,
			var x when x == ExternalGameSourceConst.Android.Id => Storefronts.Android,
			var x when x == ExternalGameSourceConst.Amazon.Id => Storefronts.Amazon,
			var x when x == ExternalGameSourceConst.AmazonLuna.Id => Storefronts.AmazonLuna,
			var x when x == ExternalGameSourceConst.AmazonAdg.Id => Storefronts.AmazonAdg,
			var x when x == ExternalGameSourceConst.EpicGamesStore.Id => Storefronts.EpicGamesStore,
			var x when x == ExternalGameSourceConst.Oculus.Id => Storefronts.Oculus,
			var x when x == ExternalGameSourceConst.Utomik.Id => Storefronts.Utomik,
			var x when x == ExternalGameSourceConst.Itchio.Id => Storefronts.Itchio,
			var x when x == ExternalGameSourceConst.XboxMarketplace.Id => Storefronts.XboxMarketplace,
			var x when x == ExternalGameSourceConst.Kartridge.Id => Storefronts.Kartridge,
			var x when x == ExternalGameSourceConst.PlaystationStoreUs.Id => Storefronts.PlaystationStore,
			var x when x == ExternalGameSourceConst.FocusEntertainment.Id => Storefronts.FocusEntertainment,
			var x when x == ExternalGameSourceConst.XboxGamePassUltimateCloud.Id => Storefronts
				.XboxGamePassUltimateCloud,
			var x when x == ExternalGameSourceConst.GameJolt.Id => Storefronts.GameJolt,
			var x when x == ExternalGameSourceConst.Igdb.Id => Storefronts.Igdb,
			_ => throw new InvalidOperationException("Unrecognised external game source")
		};
	}
}