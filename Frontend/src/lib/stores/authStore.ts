// src/lib/stores/auth.js
import { get, writable } from 'svelte/store';
import {getCookie, setCookie, deleteCookie} from '$lib/utils/cookie';

import { browser } from '$app/environment';
import { http, type ApiError } from '$lib/api/http';
import type { AxiosError } from 'axios';
import type { LoggedInUser } from '$lib/types/Authentication';

type LoginResponse = {
    tokenType: string|null,
    accessToken: string,
    expiresIn: number,
    refreshToken: string
}

type AuthStoreData = {
    accessToken: string|null;
    refreshToken: string|null;
    isAuthenticated: boolean;
    isRefreshing: boolean;
    userSession: LoggedInUser|null;
}

export const COOKIE_ACCESS_TOKEN = 'access_token';
export const COOKIE_REFRESH_TOKEN = 'refresh_token';

const REFRESH_TOKEN_EXP = 60 * 60 * 24 * 30; // 30 days

function createAuthStore() {

    const { subscribe, set, update } = writable<AuthStoreData>({
        accessToken: null,
        refreshToken: null,
        isAuthenticated: false,
        isRefreshing: false,
        userSession: null,
    });

    const refreshAccessToken = async (refreshToken: string|null) => {
        
        return new Promise((resolve, reject) => {
            update(state => {

                // If already refreshing, wait for it to complete
                if (state.isRefreshing) {

                    const checkRefresh = () => {
                        const currentState = {...state};
                        if (!currentState.isRefreshing) {
                            resolve(currentState.accessToken);
                        } else {
                            setTimeout(checkRefresh, 100);
                        }
                    };

                    checkRefresh();
                    return state;
                }

                if (!refreshToken) {
                    reject(new Error('No refresh token available'));
                    return { ...state, isAuthenticated: false };
                }

                // Set refreshing flag
                const newState = { ...state, isRefreshing: true };
                
                http
                    .post<LoginResponse>('refresh', { refreshToken }, {headers: {Authorization: `Bearer ${refreshToken}`}})
                    .then(response => {
                        const updatedAuthData = {
                            ...state,
                            accessToken: response.data.accessToken,
                            refreshToken: response.data.refreshToken || state.refreshToken,
                            isRefreshing: false,
                            isAuthenticated: true
                        };
                        
                        set(updatedAuthData);
                        
                        if (browser) {
                            setCookies(response.data.accessToken, response.data.refreshToken, response.data.expiresIn, REFRESH_TOKEN_EXP);
                        }
                        
                        resolve(response.data.accessToken);
                    })
                    .catch(error => {
                        // Refresh failed, logout user
                        set({
                            accessToken: null,
                            refreshToken: null,
                            isAuthenticated: false,
                            isRefreshing: false
                        });
                        
                        if (browser) {
                            removeCookies();
                        }
                        
                        reject(error);
                    });

                return newState;
            });
        });
    };

    const getUser = async (accessToken: string): Promise<LoggedInUser|null> => {
        try {
            const user = await http.get('api/Session/User', {headers: {Authorization: `Bearer ${accessToken}`}});
            return user.data;
        } catch(error) {
            return null;
        }
    };

    return {
        subscribe,
        login: async (email: string, password: string) => {
            try {
                const response = await http.post<LoginResponse>('login', {email, password });

                const authData = {
                    accessToken: response.data.accessToken,
                    refreshToken: response.data.refreshToken,
                    isAuthenticated: true,
                    isRefreshing: false,
                    userSession: await getUser(response.data.accessToken)
                };
                
                set(authData);
                
                // Store in cookies
                setCookies(authData.accessToken, authData.refreshToken, response.data.expiresIn, REFRESH_TOKEN_EXP);
                
                return { success: true };
            } catch (error) {
                const e = error as AxiosError<ApiError>

                const errorMessage = e.response?.data?.message || e.message || 'Login failed';
                return { success: false, error: errorMessage };
            }
        },
        refreshAccessToken,
        logout: async () => {
            // Get current state to access refresh token
            const currentState = get({ subscribe });
            
            // Optionally call logout endpoint to invalidate tokens on server
            // TODO: Implement logout endpoint
            try {
                if (currentState.refreshToken) {
                    await http.post('api/Session/Logout', {
                        refreshToken: currentState.refreshToken
                    });
                }
            } catch (error) {
                console.warn('Logout endpoint failed:', error);
            }
            
            set({
                accessToken: null,
                refreshToken: null,
                isAuthenticated: false,
                isRefreshing: false,
                userSession: null,
            });
            
            if (browser) {
                removeCookies();
            }
        },
        initialize: async () => {
            if (browser) {
                const accessToken = getCookie(COOKIE_ACCESS_TOKEN);
                const refreshToken = getCookie(COOKIE_REFRESH_TOKEN);

                if(!accessToken && refreshToken)
                    await refreshAccessToken(refreshToken);
                
                if (accessToken && refreshToken) {
                    try {
                        // You might want to validate token expiry here
                        set({
                            accessToken,
                            refreshToken,
                            isAuthenticated: true,
                            isRefreshing: false,
                            userSession: await getUser(accessToken)
                        });
                    } catch (error) {
                        console.error('Failed to parse stored auth data:', error);
                        removeCookies()
                    }
                }
            }
        }
    };
}

function setCookies(accessToken: string, refreshToken: string, accessTokenExp: number, refreshTokenExp: number) {
    setCookie(COOKIE_ACCESS_TOKEN, accessToken, accessTokenExp);
    setCookie(COOKIE_REFRESH_TOKEN, refreshToken, refreshTokenExp);
}

function removeCookies() {
    deleteCookie(COOKIE_ACCESS_TOKEN);
    deleteCookie(COOKIE_REFRESH_TOKEN);
}

export const auth = createAuthStore();