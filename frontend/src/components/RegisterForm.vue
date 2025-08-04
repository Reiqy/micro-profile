<template>
    <BaseForm :schema="formSchema" :onSubmit="handleRegister">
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
                {{ isSubmitting ? 'Registering...' : 'Register' }}
            </BaseSubmitButton>
        </template>
    </BaseForm>
</template>

<script setup lang="ts">
import { register } from '../api/auth';
import BaseInput from './base/BaseInput.vue';
import BaseForm from './base/BaseForm.vue';
import BaseSubmitButton from './base/BaseSubmitButton.vue';

const emit = defineEmits<{
    (e: 'registered'): void;
}>();

const handleRegister = async (fields: Record<string, string>, setFormError: (msg: string) => void) => {
    try {
        await register({ username: fields.username, password: fields.password });
        emit('registered');
    } catch (e) {
        setFormError('Registration failed.');
    }
}

const formSchema = (fields: Record<string, string>) => {
  return {
    username: fields.username ? null : 'Username is required.',
    password: fields.password ? null : 'Password is required.',
  };
}

</script>
