import {ref, type Ref, computed} from 'vue'

export type TranslationFunction = (key: string, options?: Record<string, string|number|bigint>) => string;

const translator: Ref<TranslationFunction> = ref(key => key);

export function setTranslator(t: TranslationFunction) {
	translator.value = t;
}

export const t = computed<TranslationFunction>(() => translator.value);