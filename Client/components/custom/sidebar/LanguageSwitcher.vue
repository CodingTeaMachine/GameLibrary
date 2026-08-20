<script setup lang="ts">
import type { LocaleDisplayProperty } from "~/lib/types/ui/Sidebar";
import {
	DropdownMenu,
	DropdownMenuContent,
	DropdownMenuItem,
	DropdownMenuTrigger
} from "~/components/shadcn/ui/dropdown-menu";
import { buttonVariants } from "~/components/shadcn/ui/button";

const { $i18n } = useNuxtApp();
const { locale: currentLocale, locales, setLocale } = useI18n();

const localeDisplayProperties = computed<Record<string, LocaleDisplayProperty>>(() => ({
	en: {
		title: $i18n.t("languages.en"),
		icon: "flag:en",
	},
	hu: {
		title: $i18n.t("languages.hu"),
		icon: "flag:hu",
	}
}));

const currentLanguage = computed(() => localeDisplayProperties.value[currentLocale.value]);

</script>

<template>
	<DropdownMenu>
		<DropdownMenuTrigger :class="[ buttonVariants({variant: 'outline', size: 'default'}), 'w-full']">
			<template v-if="currentLanguage !== undefined">
				<Icon :name="currentLanguage.icon"/>
				<span>{{ currentLanguage.title }}</span>
			</template>
			<template v-else>
				<span> ?? </span>
			</template>
		</DropdownMenuTrigger>
		<DropdownMenuContent>
			<div
				v-for="locale in locales"
				:key="localeDisplayProperties[locale.code]?.title"
				class="w-full"
				@click="setLocale(locale.code)"
			>
				<DropdownMenuItem v-if="localeDisplayProperties[locale.code] !== undefined" class="flex items-center gap-2">
					<Icon :name="localeDisplayProperties[locale.code]!.icon"/>
					<span>{{ localeDisplayProperties[locale.code]!.title }}</span>
				</DropdownMenuItem>
			</div>
		</DropdownMenuContent>
	</DropdownMenu>
</template>
