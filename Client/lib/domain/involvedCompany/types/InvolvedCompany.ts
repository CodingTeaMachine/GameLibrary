import type { BaseDbEntity } from "~/lib/types/BaseDbEntity";
import type { Company } from "~/lib/types/Igdb/Models";

export type InvolvedCompany = {
	CompanyId: number;
	Company: Company;

	IsDeveloper: boolean;
	IsPublisher: boolean;
	IsPorter: boolean;
	IsSupporter: boolean;
} & BaseDbEntity