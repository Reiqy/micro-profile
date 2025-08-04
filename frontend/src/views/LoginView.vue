<template>
    <div class="min-h-screen flex items-center justify-center bg-gray-100">
        <div class="">
            <LoginForm :onLogin="onLogin" />
            <p class="text-sm text-center text-gray-700 mt-4">
                Don’t have an account yet?
                <RouterLink to="/register" class="text-blue-600 hover:underline">
                    Register now!
                </RouterLink>
            </p>
        </div>
    </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import LoginForm from '../components/LoginForm.vue';

const router = useRouter();

const onLogin = async () => {
    await router.push('/');
}

</script>
