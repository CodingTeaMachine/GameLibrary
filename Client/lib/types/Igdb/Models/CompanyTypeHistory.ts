// Auto-generated from IGDB proto file. Do not edit manually.
import type { BaseIgdbEntity } from "./base";
import type { Company } from "./Company";
import type { CompanyType } from "./CompanyType";

export interface CompanyTypeHistory extends BaseIgdbEntity {
	company?: Company | null;
	companyType?: CompanyType | null;
	parentCompany?: Company | null;
	updatedAt?: string | null;
}