<script lang="ts">
	import RegisterForm from "$lib/compnents/register/RegisterForm.svelte";
	import GalleryVerticalEndIcon from "@lucide/svelte/icons/gallery-vertical-end";
	import { Routes } from "$lib/routes";
</script>

<div class="bg-muted flex min-h-full flex-col items-center justify-center gap-6 p-6 md:p-10">
	<div class="flex w-full max-w-sm flex-col gap-6">
		<a href={Routes.Home} class="flex items-center gap-2 self-center font-medium">
			<div class="bg-primary text-primary-foreground flex size-6 items-center justify-center rounded-md">
				<!--TODO: replace with project icon-->
				<GalleryVerticalEndIcon class="size-4" />
			</div>
			Game Library
		</a>
		<RegisterForm />
	</div>
</div>
