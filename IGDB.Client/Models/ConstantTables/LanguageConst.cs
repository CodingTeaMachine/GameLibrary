using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class LanguageConst
{
	public static readonly Language Arabic = new()
	{
		Id = 1,
		Name = "Arabic",
		NativeName = "العربية",
		Locale = "ar"
	};

	public static readonly Language ChineseSimplified = new()
	{
		Id = 2,
		Name = "Chinese (Simplified)",
		NativeName = "简体中文",
		Locale = "zh-CN"
	};

	public static readonly Language ChineseTraditional = new()
	{
		Id = 3,
		Name = "Chinese (Traditional)",
		NativeName = "繁體中文",
		Locale = "zh-TW"
	};

	public static readonly Language Czech = new()
	{
		Id = 4,
		Name = "Czech",
		NativeName = "čeština",
		Locale = "cs-CZ"
	};

	public static readonly Language Danish = new()
	{
		Id = 5,
		Name = "Danish",
		NativeName = "Dansk",
		Locale = "da-DK"
	};

	public static readonly Language Dutch = new()
	{
		Id = 6,
		Name = "Dutch",
		NativeName = "Nederlands",
		Locale = "nl-NL"
	};

	public static readonly Language English = new()
	{
		Id = 7,
		Name = "English",
		NativeName = "English (US)",
		Locale = "en-US"
	};

	public static readonly Language EnglishUk = new()
	{
		Id = 8,
		Name = "English (UK)",
		NativeName = "English (UK)",
		Locale = "en-GB"
	};

	public static readonly Language SpanishSpain = new()
	{
		Id = 9,
		Name = "Spanish (Spain)",
		NativeName = "Español (España)",
		Locale = "es-ES"
	};

	public static readonly Language SpanishMexico = new()
	{
		Id = 10,
		Name = "Spanish (Mexico)",
		NativeName = "Español (Mexico)",
		Locale = "es-MX"
	};

	public static readonly Language Finnish = new()
	{
		Id = 11,
		Name = "Finnish",
		NativeName = "Suomi",
		Locale = "fi-FI"
	};

	public static readonly Language French = new()
	{
		Id = 12,
		Name = "French",
		NativeName = "Français",
		Locale = "fr-FR"
	};

	public static readonly Language Hebrew = new()
	{
		Id = 13,
		Name = "Hebrew",
		NativeName = "עברית",
		Locale = "he-IL"
	};

	public static readonly Language Hungarian = new()
	{
		Id = 14,
		Name = "Hungarian",
		NativeName = "Magyar",
		Locale = "hu-HU"
	};

	public static readonly Language Italian = new()
	{
		Id = 15,
		Name = "Italian",
		NativeName = "Italiano",
		Locale = "it-IT"
	};

	public static readonly Language Japanese = new()
	{
		Id = 16,
		Name = "Japanese",
		NativeName = "日本語",
		Locale = "ja-JP"
	};

	public static readonly Language Korean = new()
	{
		Id = 17,
		Name = "Korean",
		NativeName = "한국어",
		Locale = "ko-KR"
	};

	public static readonly Language Norwegian = new()
	{
		Id = 18,
		Name = "Norwegian",
		NativeName = "Norsk",
		Locale = "nb-NO"
	};

	public static readonly Language Polish = new()
	{
		Id = 19,
		Name = "Polish",
		NativeName = "Polski",
		Locale = "pl-PL"
	};

	public static readonly Language PortuguesePortugal = new()
	{
		Id = 20,
		Name = "Portuguese (Portugal)",
		NativeName = "Português (Portugal)",
		Locale = "pt-PT"
	};

	public static readonly Language PortugueseBrazil = new()
	{
		Id = 21,
		Name = "Portuguese (Brazil)",
		NativeName = "Português (Brasil)",
		Locale = "pt-BR"
	};

	public static readonly Language Russian = new()
	{
		Id = 22,
		Name = "Russian",
		NativeName = "Русский",
		Locale = "ru-RU"
	};

	public static readonly Language Swedish = new()
	{
		Id = 23,
		Name = "Swedish",
		NativeName = "Svenska",
		Locale = "sv-SE"
	};

	public static readonly Language Turkish = new()
	{
		Id = 24,
		Name = "Turkish",
		NativeName = "Türkçe",
		Locale = "tr-TR"
	};

	public static readonly Language Thai = new()
	{
		Id = 25,
		Name = "Thai",
		NativeName = "ไทย",
		Locale = "th-TH"
	};

	public static readonly Language Vietnamese = new()
	{
		Id = 26,
		Name = "Vietnamese",
		NativeName = "Tiếng Việt",
		Locale = "vi-VN"
	};

	public static readonly Language German = new()
	{
		Id = 27,
		Name = "German",
		NativeName = "Deutsch",
		Locale = "de-DE"
	};

	public static readonly Language Ukrainian = new()
	{
		Id = 28,
		Name = "Ukrainian",
		NativeName = "українська",
		Locale = "uk-UA"
	};

	public static readonly IReadOnlyCollection<Language> All =
	[
		Arabic,
		ChineseSimplified,
		ChineseTraditional,
		Czech,
		Danish,
		Dutch,
		English,
		EnglishUk,
		SpanishSpain,
		SpanishMexico,
		Finnish,
		French,
		Hebrew,
		Hungarian,
		Italian,
		Japanese,
		Korean,
		Norwegian,
		Polish,
		PortuguesePortugal,
		PortugueseBrazil,
		Russian,
		Swedish,
		Turkish,
		Thai,
		Vietnamese,
		German,
		Ukrainian
	];
}