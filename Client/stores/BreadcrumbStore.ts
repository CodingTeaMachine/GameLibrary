import { defineStore } from "#imports";
import type { Breadcrumb as BreadcrumbType, Breadcrumb } from "~/lib/types/ui/Breadcrumb";
import { RouteNames } from "~/lib/Routes";

export const useBreadcrumbStore = defineStore("breadcrumb", () => {

	const { $i18n } = useNuxtApp();
	const route = useRoute();

	const currentPath = computed(() => route.path);

	const breadcrumbs = ref<Breadcrumb[]>([]);
	const isManualOverride = ref(false);

	watch(currentPath, (newPath: string) => {
		isManualOverride.value = false;
		breadcrumbs.value = getBreadcrumbParts($i18n.t.bind($i18n), newPath);
	}, { immediate: true });

	const setManualBreadcrumbs = (newBreadcrumbs: Breadcrumb[]) => {
		isManualOverride.value = true;
		breadcrumbs.value = newBreadcrumbs;
	};

	return {
		breadcrumbs,
		setBreadcrumbs: setManualBreadcrumbs
	};
});

const dynamicSegments: { pattern: RegExp; key: keyof typeof RouteNames }[] = [
	{ pattern: /^game$/, key: "view-game" },
];

function getBreadcrumbParts(translationFn: (key: string) => string, path: string): BreadcrumbType[] {
	const segments = path.split("/").filter(Boolean);

	if (segments.length === 0) return [{
		link: RouteNames.home.link,
		label: translationFn(RouteNames.home.translationKey)
	}];

	const result: BreadcrumbType[] = [];
	let i = 0;

	while (i < segments.length) {
		const segment = segments[i]!;

		// Check if this segment starts a dynamic route (e.g. 'game' followed by an ID)
		const dynamic = dynamicSegments.find(d => d.pattern.test(segment));

		if (dynamic) {

			const route = RouteNames[dynamic.key];

			result.push({
				link: route.link,
				label: translationFn(route.translationKey)
			});
			i += 2; // Skip the segment and its ID
		} else {

			//@ts-ignore
			const route = RouteNames[segment] ?? RouteNames.unknown;

			result.push({
				link: route.link,
				label: translationFn(route.translationKey)
			});
			i++;
		}
	}

	return result;
}