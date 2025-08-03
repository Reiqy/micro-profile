<template>
    <form
    @submit.prevent="onSubmit"
    novalidate
    class="space-y-4"
    >
        <div
            v-if="formError"
            class="w-full rounded bg-red-100 border border-red-300 text-red-700 px-4 py-3 text-sm mb-4"
        >
        {{ formError }}
        </div>
        <slot
            :fields="fields"
            :errors="errors"
            :isSubmitting="isSubmitting"
        />
    </form>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue';

const props = defineProps<{
    schema: (fields: Record<string, string>) => Record<string, string | null>,
    onSubmit: (
        fields: Record<string, string>,
        setFormError: (msg: string) => void
    ) => Promise<void>;
}>();

const fields = reactive<Record<string, string>>({});
const errors = reactive<Record<string, string | null>>({});
const isSubmitting = ref(false);
const formError = ref('');

const onSubmit = async () => {
    formError.value = '';
    const validationErrors = props.schema(fields);

    for (const key in validationErrors) {
        errors[key] = validationErrors[key];
    }

    const hasErrors = Object.values(validationErrors).some(msg => msg);
    if (hasErrors) {
        return;
    }

    isSubmitting.value = true;
    try {
        await props.onSubmit(fields, (msg) => formError.value = msg);
    } finally {
        isSubmitting.value = false;
    }
}
</script>
