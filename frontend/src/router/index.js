import { createRouter, createWebHistory } from 'vue-router';
import GalleryView from '../views/GalleryView.vue';
import LoginView from '../views/LoginView.vue';
import UploadView from '../views/UploadView.vue';
import { authState } from '../services/auth';

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: LoginView,
    },
  {
    path: "/:id",
    name: "detail",
    component: GalleryView,
    meta: { requiresAuth: true },
  },
 {
    path: "/",
    name: "gallery",
    component: GalleryView,
    meta: { requiresAuth: true },
  },
  {
    path: "/upload",
    name: "upload",
    component: UploadView,
    meta: { requiresAuth: true },
  },
  ],
});

router.beforeEach((to) => {
  if (to.meta.requiresAuth && !authState.isAuthenticated()) {
    return { name: "login" };
  }
  if (to.name === "login" && authState.isAuthenticated()) {
    return { name: "gallery" };
  }
});

export default router;
