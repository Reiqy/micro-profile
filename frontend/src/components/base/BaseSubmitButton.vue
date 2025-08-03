<template>
    <div class="w-full">
        <button
            type="submit"
            :disabled="props.isSubmitting"
            class="w-full flex items-center justify-center gap-2 bg-blue-600 text-white py-2 rounded hover:bg-blue-700 transition disabled:bg-gray-400 disabled:cursor-not-allowed"
        >
            <div v-if="props.isSubmitting" class="w-4 h-4 rounded-full border-2 border-white border-t-transparent animate-spin"></div>
            <slot />
        </button>
    </div>
</template>

<script setup lang="ts">
const props = defineProps<{
    isSubmitting: boolean,
}>();
</script>
