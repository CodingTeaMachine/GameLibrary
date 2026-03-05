
export enum EventType {
	RELOAD_LIBRARY = 0,
}

type EventTypePayload = {
	[EventType.RELOAD_LIBRARY]: {storefrontSlug: string}
}

const eventHandlers = new Map<EventType, Function[]>();

export const LibraryEventBus = {
	subscribe: <T extends EventType>(eventType: T, handler: (data: EventTypePayload[T]) => void) => {
		
		if(!eventHandlers.has(eventType)) {
			eventHandlers.set(eventType, []);	
		}
		
		const eventHandlersWithEventType = eventHandlers.get(eventType);
		
		if(eventHandlersWithEventType) {
			eventHandlersWithEventType.push(handler);
		}
		
		return () => {
			const eventHandlersWithEventType = eventHandlers.get(eventType);

			if(eventHandlersWithEventType) {
				const handlerIndex = eventHandlersWithEventType.indexOf(handler);
				eventHandlersWithEventType.splice(handlerIndex, 1);
			}
		}
		
	},
	
	publish: <T extends  EventType>(eventType: T, data: EventTypePayload[T]) => {
		const eventHandlersWithEventType = eventHandlers.get(eventType);
		
		if(eventHandlersWithEventType) {
			eventHandlersWithEventType.forEach(handler => handler(data));
		}
	}
}