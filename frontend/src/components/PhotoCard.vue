<template>
  <div class="photo-card" @click="$emit('click')">
    <img v-if="previewUrl" :src="previewUrl" loading="lazy" />
  </div>
</template>

<script setup>
import { ref, watch } from "vue";
import { getBlobById } from "../services/photos";

const props = defineProps({
  photo: {
    type: Object,
    required: true,
  },
});

const previewUrl = ref(null);
watch(
  () => props.photo.previewPhotoId,
  async (newId) => {
    if (newId) {

      if (previewUrl.value) {
        URL.revokeObjectURL(previewUrl.value);
      }
      previewUrl.value = await getBlobById(newId);
    }
  },
  { immediate: true }
);

</script>

<style scoped>
.photo-card {
  position: relative;
  border-radius: 8px;
  overflow: hidden;
  cursor: pointer;
  aspect-ratio: 1;
}

.photo-card img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.3s;
}

.photo-card:hover img {
  transform: scale(1.05);
}
</style>
