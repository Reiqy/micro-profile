<template>
    <div class="min-h-screen flex items-center justify-center bg-gray-100">
        <div class="">
            <RegisterForm @registered="handleRegistered" />
            <p class="text-sm text-center text-gray-700 mt-4">
                Already have an account?
                <RouterLink to="/login" class="text-blue-600 hover:underline">
                    Login now!
                </RouterLink>
            </p>
        </div>
    </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router';
import RegisterForm from '../components/RegisterForm.vue';

const router = useRouter();

const handleRegistered = async () => {
    await router.push('/login')
}

</script>
