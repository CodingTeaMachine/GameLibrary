export type TokenResponse = {
	tokenType: 'Bearer',
	accessToken: string,
	refreshToken: string,
	expiresIn: number,
}

export type LoginData = {
	email: string;
	password: string;
}