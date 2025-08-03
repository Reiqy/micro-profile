import { refreshToken } from "../api/auth";

export async function authFetch(
    input: RequestInfo,
    init: RequestInit = {}
) : Promise<Response> {
    const headers = new Headers(init.headers || {});

    if (!headers.has('Content-Type') && init.body) {
        headers.set('Content-Type', 'application/json');
    }

    const accessToken = localStorage.getItem('jwt');
    headers.set('Authorization', `Bearer ${accessToken}`);
    init.headers = headers;
    init.credentials = 'include';

    let response = await fetch(input, init);
    if (response.status == 401) {
        const username = localStorage.getItem('username');
        if (!username) {
            throw new Error('Failed to authorize request.');
        }

        const refreshResponse = await refreshToken({ username: username });
        localStorage.setItem('jwt', refreshResponse.accessToken);
        headers.set('Authorization', `Bearer ${accessToken}`);
        response = await fetch(input, init);
    }

    return response;
}
