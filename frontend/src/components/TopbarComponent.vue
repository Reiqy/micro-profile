<template>
    <div class="flex justify-between items-center px-6 py-4 bg-gray-100 border-b">
        <div class="font-semibold text-lg">MicroProfile</div>
        <div class="flex items-center gap-4">
        <span class="text-sm text-gray-700">Logged in as {{ username }}</span>
        <button
            @click="$emit('logout')"
            class="text-sm text-red-600 border border-red-600 px-3 py-1 rounded hover:bg-red-50"
        >
            Logout
        </button>
        </div>
    </div>
</template>

<script setup lang="ts">

defineProps<{
    username: string
}>();

defineEmits<{
    (e: 'logout'): void
}>();

</script>
