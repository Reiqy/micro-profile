<template>
    <div>
        <TopbarComponent :username="username" @logout="handleLogout" />
        <div class="p-4">
            <ProfilesDashboard :profiles="profiles" />
        </div>
    </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { me, logout } from '../api/auth';
import { useRouter } from 'vue-router';
import TopbarComponent from '../components/TopbarComponent.vue';
import ProfilesDashboard from '../components/ProfilesDashboard.vue';
import type { ProfileDetails } from "../generated/profile-details";

const router = useRouter();
const username = ref('');

const profiles: ProfileDetails[] = [
]

onMounted(async () => {
    try {
        const response = await me();
        username.value = response.userInfo.username;
    } catch {
        localStorage.removeItem('jwt');
        localStorage.removeItem('username')
        await router.push('/login');
    }
});

const handleLogout = async () => {
    try {
        await logout({ username: username.value });
    } finally {
        localStorage.removeItem('jwt');
        localStorage.removeItem('username');
        await router.push('/login');
    }
};
</script>
