export type SidebarItem = {
    title: string;
    url: string;
    // This should be `Component` after @lucide/svelte updates types
    icon: any;
    isActive?: boolean;
    children?: Omit<SidebarItem, "children">[];
}

export type UserData = {
    name: string,
    email: string,
    avatar: string,
}