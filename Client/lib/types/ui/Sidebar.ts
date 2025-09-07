import { type LucideIcon } from 'lucide-vue-next'

export type SidebarItem = {
	title: string;
	url: string;
	icon: LucideIcon | string;
	isActive?: boolean;
	children?: Omit<SidebarItem, "children">[];
	protected?: boolean,
	meta?: Record<string, unknown>
}

export type LocaleDisplayProperty = {
	title: string,
	icon: string,
}