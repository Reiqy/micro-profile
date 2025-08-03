<template>
    <div class="min-h-screen flex items-center justify-center bg-gray-100">
        <div class="">
            <LoginForm :onLogin="onLogin" />
        </div>
    </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import LoginForm from '../components/LoginForm.vue';

const router = useRouter();

const onLogin = () => {
    router.push('/');
}

</script>
