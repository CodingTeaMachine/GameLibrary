import wretch from 'wretch'
import dotenv from 'dotenv';

dotenv.config();

const env = process.env;
const baseUrl = `${env.BE_PROTOCOLL}://${env.BE_HOST}:${env.BE_PORT}/`

const token = "";

const http = wretch(baseUrl)
	.auth(`Bearer ${token}`)
	.options({credentials: 'include', mode: 'cors'})
	.errorType("json")
	.resolve(r => r.json());


export type ApiError = {
	message: string;
	status: number;
	error: string;
	details: string[];
}

export { http };
