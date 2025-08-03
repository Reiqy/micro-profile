import type { LoginRequestDto } from "../generated/login-request-dto";
import type { LogoutRequestDto } from "../generated/logout-request-dto";
import type { MeResponseDto } from "../generated/me-response-dto";
import type { RefreshRequestDto } from "../generated/refresh-request-dto";
import type { TokenResponseDto } from "../generated/token-response-dto";
import { authFetch } from "../utils/http";

export async function login(loginRequest: LoginRequestDto): Promise<TokenResponseDto> {
    const response = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(loginRequest),
    });

    if (!response.ok) {
        throw new Error('Login failed.');
    }

    return response.json();
}

export async function refreshToken(refresh: RefreshRequestDto) : Promise<TokenResponseDto> {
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

export async function logout(user: LogoutRequestDto): Promise<void> {
    const response = await authFetch('/api/auth/logout', {
        method: 'POST',
        body: JSON.stringify(user),
    });

    if (!response.ok) {
        throw new Error('Logout failed.');
    }
}

export async function me(): Promise<MeResponseDto> {
    const response = await authFetch('/api/auth/me', {
        method: 'GET',
    });

    if (!response.ok) {
        throw new Error('Failed to receive current user info.');
    }

    return response.json();
}
