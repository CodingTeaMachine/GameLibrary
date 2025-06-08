export function getCookie(name: string): string | null {
	const match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
	return match ? decodeURIComponent(match[2]) : null;
}

export function setCookie(name: string, value: string, expires: number): void {
	document.cookie = `${name}=${encodeURIComponent(value)}; path=/; max-age=${expires}`;
}

export function deleteCookie(name: string): void {
	document.cookie = `${name}=; path=/; max-age=0`;
}