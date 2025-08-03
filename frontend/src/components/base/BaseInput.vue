<template>
    <div class="w-full">
        <input
            ref="inputRef"
            :type="props.type"
            :placeholder="props.placeholder"
            :value="props.modelValue"
            @input="handleInput"
            :class="[
                'w-full px-4 py-2 bg-white border rounded focus:outline-none focus:ring',
                error ? 'border-red-500 focus:ring-red-300' : ''
            ]"
            v-bind="attrs"
        />
        <p v-if="error"
        class="text-sm text-red-600 mt-1 break-words"
        >
        {{ error }}
        </p>
    </div>
</template>

<script setup lang="ts">
import { useAttrs, ref } from 'vue';

const props = defineProps<{
    modelValue?: string,
    type?: string,
    placeholder?: string,
    error?: string | null,
}>();

const attrs = useAttrs();

const emit = defineEmits<{ (e: 'update:modelValue', value: string): void }>();

const inputRef = ref<HTMLInputElement | null>(null);

const handleInput = (event: Event) => {
    const target = event.target as HTMLInputElement;
    emit('update:modelValue', target.value);
}

</script>
