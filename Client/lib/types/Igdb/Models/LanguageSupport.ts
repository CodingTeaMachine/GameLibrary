// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Game } from "./Game";
import type { Language } from "./Language";
import type { LanguageSupportType } from "./LanguageSupportType";

export interface LanguageSupport extends BaseIgdbEntity {
	game?: Game | null;
	language?: Language | null;
	languageSupportType?: LanguageSupportType | null;
	updatedAt?: string | null;
}