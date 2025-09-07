/**
 * The key is the name of the field the error is connected to, and the value is the error message
 */
export type FormError = {
	[key: PropertyKey]: string
};