export type TextInputType = 'email' | 'password' | 'text';

export type TextInputProps = {
  	type: TextInputType,
	label?: string,
	required?: boolean,
	placeholder?: string,
};