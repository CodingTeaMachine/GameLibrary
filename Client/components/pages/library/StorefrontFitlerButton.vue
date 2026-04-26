<script setup lang="ts">
import { useSyncSupportedStorefronts } from "~/lib/constants/Storefront";
import { CheckIcon, ChevronsUpDownIcon } from "lucide-vue-next";
import { Popover, PopoverContent, PopoverTrigger } from "~/components/shadcn/ui/popover";
import { Button } from "~/components/shadcn/ui/button";
import {
	Command,
	CommandEmpty,
	CommandGroup,
	CommandInput,
	CommandItem,
	CommandList
} from "~/components/shadcn/ui/command";
import { cn } from "~/lib/Utils";
import StorefrontIcon from "~/components/custom/misc/StorefrontIcon.vue";


const selectedStorefrontIdList = defineModel<number[]>({ default: () => [] });

const userStore = useUserStore();

const { $i18n } = useNuxtApp();

const isOpen = ref(false);

const supportedStorefronts = useSyncSupportedStorefronts();

const supportedStorefrontNames = computed<{ [key: number]: string }>(() => {
	const result: { [key: number]: string } = {};

	supportedStorefronts.forEach(storefront =>
		result[storefront.Id] = storefront.Name
	);

	return result;
});

const connectedStorefrontList = computed(() => userStore.userSession!.ConnectedStorefronts);


const selectedStorefrontObjectList = computed(() => supportedStorefronts.filter(storefront => selectedStorefrontIdList.value.includes(storefront.Id)));

const comboboxTitle = computed(() => selectedStorefrontObjectList.value.length > 0
	? selectedStorefrontObjectList.value.map(storefront => supportedStorefrontNames.value[storefront.Id]).join(", ")
	: $i18n.t("pages.library.filter_fields.libraries"));

function selectStorefront(storefrontId: number) {
	if (selectedStorefrontIdList.value.includes(storefrontId)) {
		selectedStorefrontIdList.value = selectedStorefrontIdList.value.filter(id => id !== storefrontId);
	} else {
		selectedStorefrontIdList.value.push(storefrontId);
	}
}

onMounted(() => {
	selectedStorefrontIdList.value = connectedStorefrontList.value.map(storefront => storefront.Id);
});

</script>

<template>
	<Popover v-model:open="isOpen">
		<PopoverTrigger as-child>
			<Button
				variant="outline"
				role="combobox"
				:aria-expanded="isOpen"
				class="w-[200px] justify-between"
			>
				{{ comboboxTitle }}
				<ChevronsUpDownIcon class="opacity-50"/>
			</Button>
		</PopoverTrigger>
		<PopoverContent class="w-[200px] p-0">
			<Command>
				<CommandInput class="h-9" :placeholder="$i18n.t('pages.library.filter_fields.select_libraries')"/>
				<CommandList>
					<CommandEmpty>{{ $i18n.t("common.error_messages.no_items_found") }}</CommandEmpty>
					<CommandGroup>
						<CommandItem
							v-for="storefront in connectedStorefrontList"
							:key="storefront.Id"
							:value="storefront.Id"
							@select="ev => selectStorefront(ev.detail.value as number)"
						>
							<div>
								<StorefrontIcon :StorefrontId="storefront.Id"/>
								{{ storefront.Name }}
							</div>
							<CheckIcon
								:class="cn(
									'ml-auto',
									selectedStorefrontIdList.includes(storefront.Id) ? 'opacity-100' : 'opacity-0'
								)"
							/>
						</CommandItem>
					</CommandGroup>
				</CommandList>
			</Command>
		</PopoverContent>
	</Popover>

</template>

<style scoped>

</style>