<template>
  <div class="login">
    <form @submit.prevent="handleLogin" class="login__form form">
      <h2 class="form__title">Přihlášení</h2>

      <div v-if="error" class="form__error">{{ error }}</div>

      <div class="form__group">
        <label for="username" class="form__label">Uživatelské jméno</label>
        <input
          id="username"
          v-model="username"
          type="text"
          class="form__input"
          required
          maxlength="250"
        />
      </div>

      <div class="form__group">
        <label for="password" class="form__label">Heslo</label>
        <input
          id="password"
          v-model="password"
          type="password"
          class="form__input"
          required
          maxlength="250"
        />
      </div>

      <button type="submit" class="btn btn--primary btn--block" :disabled="loading">
        {{ loading ? "Přihlašování..." : "Přihlásit" }}
      </button>
    </form>
  </div>
</template>

<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import { login } from "../services/auth";

const router = useRouter();

const username = ref("");
const password = ref("");
const loading = ref(false);
const error = ref("");

async function handleLogin() {
  error.value = "";
  loading.value = true;

  const success = await login(username.value, password.value);

  loading.value = false;

  if (success) {
    router.push({ name: "gallery" });
  } else {
    error.value = "Neplatné přihlašovací údaje";
  }
}
</script>

<style scoped>
.login {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  padding: 1rem;
}

.login__form {
  background: var(--color-bg-secondary);
  padding: 2rem;
  border-radius: 8px;
  width: 100%;
  max-width: 400px;
}

.form__title {
  margin: 0 0 1.5rem;
  text-align: center;
}

.form__group {
  margin-bottom: 1rem;
}

.form__label {
  display: block;
  margin-bottom: 0.5rem;
  font-size: 0.9rem;
}

.form__input {
  width: 100%;
  padding: 0.75rem;
  border: 1px solid var(--color-border);
  border-radius: 4px;
  background: var(--color-bg-tertiary);
  color: var(--color-text-inverse);
  font-size: 1rem;
  box-sizing: border-box;
}

.form__input:focus {
  outline: none;
  border-color: var(--color-primary);
}

.form__error {
  background: var(--color-danger);
  color: var(--color-text-inverse);
  padding: 0.75rem;
  border-radius: 4px;
  margin-bottom: 1rem;
  text-align: center;
}
</style>
