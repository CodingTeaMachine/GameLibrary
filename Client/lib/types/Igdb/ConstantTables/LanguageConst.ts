import type { Language } from "~/lib/types/Igdb/Models";

export const LanguageConst = {
	Arabic: {
		id: 1,
		name: "Arabic",
		nativeName: "العربية",
		locale: "ar",
	},

	ChineseSimplified: {
		id: 2,
		name: "Chinese (Simplified)",
		nativeName: "简体中文",
		locale: "zh-CN",
	},

	ChineseTraditional: {
		id: 3,
		name: "Chinese (Traditional)",
		nativeName: "繁體中文",
		locale: "zh-TW",
	},

	Czech: {
		id: 4,
		name: "Czech",
		nativeName: "čeština",
		locale: "cs-CZ",
	},

	Danish: {
		id: 5,
		name: "Danish",
		nativeName: "Dansk",
		locale: "da-DK",
	},

	Dutch: {
		id: 6,
		name: "Dutch",
		nativeName: "Nederlands",
		locale: "nl-NL",
	},

	English: {
		id: 7,
		name: "English",
		nativeName: "English (US)",
		locale: "en-US",
	},

	EnglishUk: {
		id: 8,
		name: "English (UK)",
		nativeName: "English (UK)",
		locale: "en-GB",
	},

	SpanishSpain: {
		id: 9,
		name: "Spanish (Spain)",
		nativeName: "Español (España)",
		locale: "es-ES",
	},

	SpanishMexico: {
		id: 10,
		name: "Spanish (Mexico)",
		nativeName: "Español (Mexico)",
		locale: "es-MX",
	},

	Finnish: {
		id: 11,
		name: "Finnish",
		nativeName: "Suomi",
		locale: "fi-FI",
	},

	French: {
		id: 12,
		name: "French",
		nativeName: "Français",
		locale: "fr-FR",
	},

	Hebrew: {
		id: 13,
		name: "Hebrew",
		nativeName: "עברית",
		locale: "he-IL",
	},

	Hungarian: {
		id: 14,
		name: "Hungarian",
		nativeName: "Magyar",
		locale: "hu-HU",
	},

	Italian: {
		id: 15,
		name: "Italian",
		nativeName: "Italiano",
		locale: "it-IT",
	},

	Japanese: {
		id: 16,
		name: "Japanese",
		nativeName: "日本語",
		locale: "ja-JP",
	},

	Korean: {
		id: 17,
		name: "Korean",
		nativeName: "한국어",
		locale: "ko-KR",
	},

	Norwegian: {
		id: 18,
		name: "Norwegian",
		nativeName: "Norsk",
		locale: "nb-NO",
	},

	Polish: {
		id: 19,
		name: "Polish",
		nativeName: "Polski",
		locale: "pl-PL",
	},

	PortuguesePortugal: {
		id: 20,
		name: "Portuguese (Portugal)",
		nativeName: "Português (Portugal)",
		locale: "pt-PT",
	},

	PortugueseBrazil: {
		id: 21,
		name: "Portuguese (Brazil)",
		nativeName: "Português (Brasil)",
		locale: "pt-BR",
	},

	Russian: {
		id: 22,
		name: "Russian",
		nativeName: "Русский",
		locale: "ru-RU",
	},

	Swedish: {
		id: 23,
		name: "Swedish",
		nativeName: "Svenska",
		locale: "sv-SE",
	},

	Turkish: {
		id: 24,
		name: "Turkish",
		nativeName: "Türkçe",
		locale: "tr-TR",
	},

	Thai: {
		id: 25,
		name: "Thai",
		nativeName: "ไทย",
		locale: "th-TH",
	},

	Vietnamese: {
		id: 26,
		name: "Vietnamese",
		nativeName: "Tiếng Việt",
		locale: "vi-VN",
	},

	German: {
		id: 27,
		name: "German",
		nativeName: "Deutsch",
		locale: "de-DE",
	},

	Ukrainian: {
		id: 28,
		name: "Ukrainian",
		nativeName: "українська",
		locale: "uk-UA",
	},

} as const satisfies Record<string, Language>;

export const AllLanguages: readonly Language[] = Object.values(LanguageConst);
