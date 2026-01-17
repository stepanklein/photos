<template>
  <div class="gallery">
    <div v-if="loading" class="gallery__status gallery__status--loading">
      Načítání...
    </div>

    <div v-else-if="photos.length === 0" class="gallery__status gallery__status--empty">
      <p class="gallery__status-text">Žádné fotografie.</p>
      <router-link :to="{ name: 'Upload' }" class="btn btn--primary">
        Nahrát první
      </router-link>
    </div>

    <div v-else class="gallery__grid">
      <PhotoCard
        v-for="photo in photos"
        :key="photo.id"
        :photo="photo"
        @click="openModal(photo)"
        @delete="handleDelete(photo.id)"
      />
    </div>

    <PhotoModal
      v-if="selectedPhoto"
      :photo="selectedPhoto"
      @close="closeModal"
      @delete="handleDeleteFromModal"
    />
  </div>
</template>

<script setup>
import { ref, watch, onMounted } from "vue";
import { useRoute, useRouter } from "vue-router";
import { fetchPhotos, fetchPhoto, deletePhoto } from "../services/photos";
import PhotoCard from "../components/PhotoCard.vue";
import PhotoModal from "../components/PhotoModal.vue";

const route = useRoute();
const router = useRouter();

const photos = ref([]);
const loading = ref(true);
const selectedPhoto = ref(null);

async function loadPhotos() {
  loading.value = true;
  try {
    photos.value = await fetchPhotos();
  } catch (err) {
    console.error("Chyba při načítání fotek:", err);
  } finally {
    loading.value = false;
  }
}

function openModal(photo) {
  router.push({ name: "detail", params: { id: photo.id } });
}

function closeModal() {
  router.push({ name: "gallery" });
}

async function handleDelete(id) {
  if (!confirm("Opravdu chcete smazat tuto fotografii?")) return;

  try {
    await deletePhoto(id);
    photos.value = photos.value.filter((p) => p.id !== id);
  } catch (err) {
    console.error("Chyba při mazání:", err);
    alert("Nepodařilo se smazat fotografii");
  }
}

async function handleDeleteFromModal(id) {
  await handleDelete(id);
  closeModal();
}

watch(
  () => route.params.id,
  async (id) => {
    if (id) {
      let photo = photos.value.find((p) => p.id === id);

      if (!photo) {
        try {
          photo = await fetchPhoto(id);
        } catch (err) {
          console.error("Fotka nenalezena:", err);
          router.push({ name: "gallery" });
          return;
        }
      }

      selectedPhoto.value = photo;
    } else {
      selectedPhoto.value = null;
    }
  },
  { immediate: true }
);

onMounted(loadPhotos);
</script>

<style scoped>
.gallery {
  padding: 2rem;
  max-width: 1400px;
  margin: 0 auto;
}

.gallery__grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 1.5rem;
}

.gallery__status {
  text-align: center;
  padding: 3rem;
  color: var(--color-text-muted);
  font-size: 1.2rem;
}

.gallery__status--empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1rem;
}

.gallery__status-text {
  margin: 0;
}
</style>
