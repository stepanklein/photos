<template>
  <div class="modal" @click.self="$emit('close')">
    <div class="modal__content">
      <button class="modal__close" @click="$emit('close')">✕</button>

      <img :src="detailUrl" class="modal__image" />

      <div class="modal__footer">
        <span class="modal__date">{{ formattedDate }}</span>
        <div class="modal__actions">

          <button class="btn btn--danger" @click="$emit('delete', photo.id)">
             Smazat
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed, ref, watch} from "vue";
import {getBlobById } from "../services/photos";

const props = defineProps({
  photo: {
    type: Object,
    required: true,
  },
});

const emit = defineEmits(["close", "delete"]);

const copied = ref(false);

const detailUrl = ref(null)

watch(
  () => props.photo.detailPhotoId,
  async (newId) => {
    if (newId) {

      if (detailUrl.value) {
        URL.revokeObjectURL(detailUrl.value);
      }
      detailUrl.value = await getBlobById(newId);
    }
  },
  { immediate: true }
);



const formattedDate = computed(() => {
  if (!props.photo.photoCreated) return "";
  return new Date(props.photo.photoCreated).toLocaleString("cs-CZ");
});

</script>

<style scoped>
.modal {
  position: fixed;
  inset: 0;
  background: var(--color-overlay-dark);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
  padding: 1rem;
}

.modal__content {
  position: relative;
  max-width: 90vw;
  max-height: 90vh;
  display: flex;
  flex-direction: column;
}

.modal__image {
  max-width: 100%;
  max-height: calc(90vh - 60px);
  object-fit: contain;
  border-radius: 8px;
}

.modal__close {
  position: absolute;
  top: -40px;
  right: 0;
  background: none;
  border: none;
  color: var(--color-text-inverse);
  font-size: 1.5rem;
  cursor: pointer;
  padding: 0.5rem;
  transition: color 0.3s;
}

.modal__close:hover {
  color: var(--color-danger);
}

.modal__footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 0;
}

.modal__date {
  color: var(--color-text-muted);
}

.modal__actions {
  display: flex;
  gap: 0.5rem;
}
</style>
