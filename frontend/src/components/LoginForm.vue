<template>
    <BaseForm :schema="formSchema" :onSubmit="handleLogin">
        <template #default="{ fields, errors, isSubmitting }">
            <BaseInput
                v-model="fields.username"
                :error="errors.username"
                type="text"
                placeholder="Username"
            />
            <BaseInput
                v-model="fields.password"
                :error="errors.password"
                type="password"
                placeholder="Password"
                required
            />
            <BaseSubmitButton
                :isSubmitting="isSubmitting"
            >
                {{ isSubmitting ? 'Logging in...' : 'Login' }}
            </BaseSubmitButton>
        </template>
    </BaseForm>
</template>

<script setup lang="ts">
import { login } from '../api/auth';
import BaseInput from './base/BaseInput.vue';
import BaseForm from './base/BaseForm.vue';
import BaseSubmitButton from './base/BaseSubmitButton.vue';

const props = defineProps<{
    onLogin: () => void,
}>();

const handleLogin = async (fields: Record<string, string>, setFormError: (msg: string) => void) => {
    try {
        const loginResponse = await login({ username: fields.username, password: fields.password });
        localStorage.setItem('username', fields.username);
        localStorage.setItem('jwt', loginResponse.accessToken);
        props.onLogin();
    } catch (e) {
        setFormError('Login failed.');
    }
}

const formSchema = (fields: Record<string, string>) => {
  return {
    username: fields.username ? null : 'Username is required.',
    password: fields.password ? null : 'Password is required.',
  };
}

// async function handleLogout() {
//     try {
//         const storedUsername = localStorage.getItem('username');
//         if (!storedUsername) {
//             return;
//         }

//         await logout({ username: storedUsername });
//     } finally {
//         localStorage.removeItem('jwt');
//         localStorage.removeItem('username');

//         username.value = '';
//         loggedIn.value = false;
//     }
// }

// onMounted(async () => {
//     const accessToken = localStorage.getItem('jwt');

//     if (!accessToken) {
//         return;
//     }

//     try {
//         const meResponse = await me();
//         username.value = meResponse.username;
//         loggedIn.value = true;
//     } catch {
//         localStorage.removeItem('jwt');
//         localStorage.removeItem('username');
//     }
// });

</script>
