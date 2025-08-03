<template>
    <div v-if="loggedIn">
        Logged in as {{ username }}.
        <button @click="handleLogout">Logout</button>
    </div>
    <form v-else @submit.prevent="handleLogin">
        <input v-model="loginUsername" placeholder="Username" />
        <input v-model="loginPassword" placeholder="Password" type="password" />
        <button type="submit">Login</button>
        <p v-if="loginError">{{ loginError }}</p>
    </form>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { login, logout, me } from '../api/auth';

const loggedIn = ref(false);
const username = ref('');

const loginUsername = ref('');
const loginPassword = ref('');
const loginError = ref('');

async function handleLogin() {
    try {
        const loginResponse = await login({ username: loginUsername.value, password: loginPassword.value });
        localStorage.setItem('username', loginUsername.value);
        localStorage.setItem('jwt', loginResponse.accessToken);

        const meResponse = await me();
        username.value = meResponse.username;
        loggedIn.value = true;

        loginError.value = '';
    } catch (e) {
        loginError.value = 'Login failed.';
    }
}

async function handleLogout() {
    try {
        const storedUsername = localStorage.getItem('username');
        if (!storedUsername) {
            return;
        }

        await logout({ username: storedUsername });
    } finally {
        localStorage.removeItem('jwt');
        localStorage.removeItem('username');

        username.value = '';
        loggedIn.value = false;
    }
}

onMounted(async () => {
    const accessToken = localStorage.getItem('jwt');

    if (!accessToken) {
        return;
    }

    try {
        const meResponse = await me();
        username.value = meResponse.username;
        loggedIn.value = true;
    } catch {
        localStorage.removeItem('jwt');
        localStorage.removeItem('username');
    }
});

</script>
