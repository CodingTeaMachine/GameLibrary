type Handler<T> = (data: T) => void;
export type UnsubscribeMethod = () => void;

export function createEventBus<PayloadMap extends Record<string | number, unknown>>() {
	const eventHandlers = new Map<keyof PayloadMap, Handler<any>[]>();

	const subscribe = <T extends keyof PayloadMap>(
		eventType: T,
		handler: Handler<PayloadMap[T]>
	): UnsubscribeMethod => {
		if (!eventHandlers.has(eventType)) {
			eventHandlers.set(eventType, []);
		}

		const handlersWithEventType = eventHandlers.get(eventType)!;
		handlersWithEventType.push(handler);

		return () => {
			const handlersWithEventType = eventHandlers.get(eventType);
			if (handlersWithEventType) {
				const handlerIndex = handlersWithEventType.indexOf(handler);
				if (handlerIndex !== -1) {
					handlersWithEventType.splice(handlerIndex, 1);
				}
			}
		};
	};

	const once = <T extends keyof PayloadMap>(
		eventType: T,
		handler: Handler<PayloadMap[T]>
	) => {
		const wrappedHandler: Handler<PayloadMap[T]> = (data) => {
			unsubscribe();
			handler(data);
		};
		const unsubscribe = subscribe(eventType, wrappedHandler);
		return unsubscribe;
	};

	const clear = <T extends keyof PayloadMap>(eventType?: T) => {
		if (eventType === undefined) {
			eventHandlers.clear();
		} else {
			eventHandlers.delete(eventType);
		}
	};

	const publish = <T extends keyof PayloadMap>(eventType: T, data: PayloadMap[T] | null = null) => {
		const handlersWithEventType = eventHandlers.get(eventType);
		if (handlersWithEventType) {
			handlersWithEventType.forEach((handler) => handler(data));
		}
	};

	return { subscribe, once, clear, publish };
}