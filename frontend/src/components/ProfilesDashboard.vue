<template>
    <div class="p-6">
        <h2 class="text-xl font-semibold mb-4">My Profiles</h2>

        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">

        <button
            @click="onCreateProfile"
            class="flex items-center justify-center border-2 border-dashed border-gray-400 rounded-lg h-40 hover:border-blue-500 hover:bg-blue-50 transition-colors"
        >
            <span class="text-4xl text-gray-500">+</span>
        </button>

        <div
            v-for="profile in props.profiles"
            :key="profile.slug"
            class="border rounded-lg p-4 bg-white shadow hover:shadow-md transition cursor-pointer"
            @click="() => onProfileClick(profile)"
        >
            <h3 class="text-lg font-semibold mb-2">{{ profile.name }}</h3>
            <p class="text-sm text-gray-600">Last updated: {{ profile.updatedAt }}</p>
        </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { defineProps, defineEmits } from 'vue';
import type { ProfileDetails } from "../generated/profile-details";

const props = defineProps<{
    profiles: ProfileDetails[];
}>();

const emit = defineEmits<{
    (e: 'create-profile'): void;
    (e: 'select-profile', profile: ProfileDetails): void;
}>();

const onCreateProfile = () => {
    emit('create-profile');
};

const onProfileClick = (profile: ProfileDetails) => {
    emit('select-profile', profile);
};
</script>
