import { createEventBus } from "~/lib/events/EventBus";

export enum EventType {
	RELOAD_LIBRARY = 0,
}

type EventTypePayload = {
	[EventType.RELOAD_LIBRARY]: {storefrontSlug: string}
}


export const LibraryEventBus = createEventBus<EventTypePayload>();