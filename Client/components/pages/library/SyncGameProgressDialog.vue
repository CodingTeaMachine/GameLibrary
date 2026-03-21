<script setup lang="ts">

import { Dialog, DialogContent, DialogHeader, DialogTitle } from "~/components/shadcn/ui/dialog";

const {$i18n} = useNuxtApp();

type Props = {
	open: boolean
}

const props = defineProps<Props>();

</script>

<template>
	<Dialog :open="open">
		<DialogContent>
			<DialogHeader>
				<DialogTitle>{{$i18n.t('pages.library.sync_games_dialog.title')}}</DialogTitle>
			</DialogHeader>
		</DialogContent>
	</Dialog>
</template>

<style scoped>

</style>