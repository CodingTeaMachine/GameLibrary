import { type LucideIcon } from 'lucide-vue-next'

export type SidebarItem<MetaType extends object = {}> = {
	title: string;
	url: string;
	icon: LucideIcon | string;
	isActive?: boolean;
	children?: SidebarChildItem[];
	protected?: boolean,
	meta?: MetaType
}

export type SidebarChildItem<MetaType extends object = {}> = Omit<SidebarItem<MetaType>, "children">;

export type LocaleDisplayProperty = {
	title: string,
	icon: string,
}