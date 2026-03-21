import {z} from 'zod';
import { type LucideIcon } from 'lucide-vue-next'

import type { Storefront as StorefrontType } from "~/lib/domain/storefront/types/Storefront";


export enum Storefront {
	All = 0,
	Steam = 1,
}

export const storefrontIdSchema = z.coerce.number().pipe(z.enum(Storefront));

export const useSupportedStorefronts = (): StorefrontType[] => {
	const {$i18n} = useNuxtApp();
	
	return [
		{
			Id: Storefront.Steam,
			Name: $i18n.t('library_providers.steam'),
			UrlName: "steam",
		}
	]
};

export const StorefrontIcons: Record<number, string|LucideIcon> = {
	[Storefront.Steam]: 'fa6-brands-steam-symbol',
}