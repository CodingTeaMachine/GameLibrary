import { z } from 'zod/v4'

// Used in hooks.server.ts
export async function setZodLocale(locale: string): Promise<void> {
    
    if(!(locale in z.locales))
        return;

  await loadLocale(locale);
    
}

async function loadLocale(locale: string) {
    const { default: localeToSet } = await import( /* @vite-ignore */ `zod/v4/locales/${locale}.js`);
    z.config(localeToSet());
}