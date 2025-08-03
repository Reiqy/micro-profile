import { authFetch } from "../utils/http";

export interface LoginResponse {
    accessToken: string;
}

export interface UserLoginDto {
    username: string;
    password: string;
}

export interface UserRefreshDto {
    username: string;
}

export interface UserLogoutDto {
    username: string;
}

export interface UserInfoDto {
    username: string;
}

export async function login(user: UserLoginDto): Promise<LoginResponse> {
    const response = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(user),
    });

    if (!response.ok) {
        throw new Error('Login failed.');
    }

    return response.json();
}

export async function refreshToken(refresh: UserRefreshDto) : Promise<LoginResponse> {
    const response = await fetch('/api/auth/refresh', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(refresh),
    });

    if (!response.ok) {
        throw new Error('Refresh failed.');
    }

    return response.json();
}

export async function logout(user: UserLogoutDto): Promise<LoginResponse> {
    const response = await authFetch('/api/auth/logout', {
        method: 'POST',
        body: JSON.stringify(user),
    });

    if (!response.ok) {
        throw new Error('Logout failed.');
    }

    return response.json();
}

export async function me(): Promise<UserInfoDto> {
    const response = await authFetch('/api/auth/me', {
        method: 'GET',
    });

    if (!response.ok) {
        throw new Error('Failed to receive current user info.');
    }

    return response.json();
}
