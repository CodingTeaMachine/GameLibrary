import { createEventBus } from "~/lib/events/EventBus";

export enum EventType {
	OPEN_LOGIN_CODE_DIALOG = 0,
}

type EventTypePayload = {
	[EventType.OPEN_LOGIN_CODE_DIALOG]: null
}


export const EpicGamesLoginEventBus = createEventBus<EventTypePayload>();