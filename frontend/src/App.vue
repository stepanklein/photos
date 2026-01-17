<script setup>
import { RouterLink, RouterView, useRouter } from 'vue-router'
import { authState } from "@/services/auth";


const router = useRouter();

function handleLogout() {
  authState.logout();
	  router.push({ name: "login" });
}
</script>

<template>
 <header v-if="authState.isAuthenticated()" class="header">
      <h1 class="header__title">Fotky</h1>
  <nav class="header__nav">
      <RouterLink class="nav__link" to="/">Galerie</RouterLink>
      <RouterLink class="nav__link" to="/upload">Nahrát Fotografie</RouterLink>
  </nav>
      <button @click="handleLogout" class="btn">Odhlásit</button>
</header>
  <RouterView />
</template>

<style scoped>
.app__main {
  min-height: calc(100vh - 70px);
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 2rem;
  background: var(--color-bg-secondary);
  border-bottom: 1px solid var(--color-border);
}

.header__title {
  margin: 0;
  font-size: 1.5rem;
}

.header__nav {
  display: flex;
  align-items: center;
  gap: 1rem;
.nav__link {
  color: var(--color-text-muted);
  text-decoration: none;
  padding: 0.5rem 1rem;
  border-radius: 4px;
  transition: all 0.3s;
}

.nav__link:hover {
  color: var(--color-text-inverse);
  background: var(--color-bg-tertiary);
}

.nav__link.router-link-active {
  color: var(--color-primary);
}
}

</style>
