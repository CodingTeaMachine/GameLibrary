// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { CompanyLogo } from "./CompanyLogo";
import type { CompanySize } from "./CompanySize";
import type { CompanyStatus } from "./CompanyStatus";
import type { CompanyTypeHistory } from "./CompanyTypeHistory";
import type { CompanyWebsite } from "./CompanyWebsite";
import type { DateFormat } from "./DateFormat";
import type { Game } from "./Game";

export interface Company extends BaseIgdbEntity {
	changeDate?: string | null;
	changedCompanyId?: Company | null;
	country?: number | null;
	description?: string | null;
	developed?: Game[] | null;
	logo?: CompanyLogo | null;
	name?: string | null;
	parent?: Company | null;
	published?: Game[] | null;
	slug?: string | null;
	startDate?: string | null;
	updatedAt?: string | null;
	url?: string | null;
	websites?: CompanyWebsite[] | null;
	status?: CompanyStatus | null;
	startDateFormat?: DateFormat | null;
	changeDateFormat?: DateFormat | null;
	companySize?: CompanySize | null;
	companyTypeHistories?: CompanyTypeHistory[] | null;
}