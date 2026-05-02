// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Company } from "./Company";
import type { Game } from "./Game";

export interface InvolvedCompany extends BaseIgdbEntity {
	company?: Company | null;
	developer?: boolean | null;
	game?: Game | null;
	porting?: boolean | null;
	publisher?: boolean | null;
	supporting?: boolean | null;
	updatedAt?: string | null;
}