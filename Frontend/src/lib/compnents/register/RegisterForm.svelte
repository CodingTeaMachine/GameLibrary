<script lang="ts">
    import { Button } from "$lib/shadcn/components/ui/button/index.js";
    import * as Card from "$lib/shadcn/components/ui/card/index.js";
    import { Label } from "$lib/shadcn/components/ui/label/index.js";
    import { Input } from "$lib/shadcn/components/ui/input/index.js";
    import { cn } from "$lib/utils.js";
    import type { HTMLAttributes } from "svelte/elements";
    import { m } from "$lib/paraglide/messages";
    import { Routes } from "$lib/routes";

    let {class: className, ...restProps}: HTMLAttributes<HTMLDivElement> = $props();
</script>

<div class={cn("flex flex-col gap-4", className)} {...restProps}>
    <Card.Root>
        <Card.Header class="text-center">
            <Card.Title class="text-xl">{m["pages.register.welcome"]()}</Card.Title>
        </Card.Header>
        <Card.Content>
            <form>
                <div class="grid gap-6 mb-4">

                    <div class="grid gap-3">
                        <Label for="first-name">{m['common.inputs.first_name']()}</Label>
                        <Input id="first-name" name="firstName" type="text" placeholder={m['common.placeholders.first_name']()} required/>
                    </div>

                    <div class="grid gap-3">
                        <Label for="last-name">{m['common.inputs.last_name']()}</Label>
                        <Input id="last-name" name="lastName" type="text" placeholder={m['common.placeholders.last_name']()} required/>
                    </div>
                    
                    <div class="grid gap-3">
                        <Label for="email">{m['common.inputs.email']()}</Label>
                        <Input id="email" name="email" type="email" placeholder={m['common.placeholders.email']()} required/>
                    </div>

                    <div class="grid gap-3">
                        <Label for="password">{m['common.inputs.password']()}</Label>
                        <Input id="password" name="password" type="password" required/>
                    </div>

                    <div class="grid gap-3">
                        <Label for="password-re">{m['common.inputs.password_re']()}</Label>
                        <Input id="password-re" name="passwordRe" type="password" required/>
                    </div>

                    <Button type="submit" class="w-full">{m['common.phrases.register']()}</Button>
                </div>
                <div class="text-center text-sm">
                    {m['pages.register.already_have_an_account']()}
                    <a href={Routes.Login} class="underline underline-offset-4"> {m['common.phrases.login']()} </a>
                </div>
            </form>
        </Card.Content>
    </Card.Root>
    <div class="text-muted-foreground *:[a]:hover:text-primary *:[a]:underline *:[a]:underline-offset-4 text-balance text-center text-xs">
        {@html m['pages.login.terms_and_service']({
            terms_link: Routes.TermsOfService,
            privacy_link: Routes.PrivacyPolicy
        })}
    </div>
</div>
