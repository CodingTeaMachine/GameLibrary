import {z} from 'zod';

export enum Storefront {
	All = 0,
	Steam = 1,
}

export type StorefrontName = Lowercase<keyof typeof Storefront>;

const providerNames = Object.keys(Storefront)
	.filter((key) => Number.isNaN(Number(key)))
	.map((key) => key.toLowerCase()) as [string, ...string[]];

export const storefrontNameSchema = z.enum(providerNames);