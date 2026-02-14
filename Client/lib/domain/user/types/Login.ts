export type TokenResponse = {
	TokenType: 'Bearer',
	AccessToken: string,
	RefreshToken: string,
	ExpiresIn: number,
}

export type LoginData = {
	email: string;
	password: string;
}