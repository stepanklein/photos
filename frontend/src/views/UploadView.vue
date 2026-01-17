<template>
  <div class="upload">
    <h2 class="upload__title">Nahrát fotografii</h2>

    <label
      class="upload__dropzone dropzone"
      :class="{ 'dropzone--active': dragging }"
      @dragover.prevent="dragging = true"
      @dragleave="dragging = false"
      @drop.prevent="handleDrop">
      <input
        type="file"
        accept="image/*"
        class="dropzone__input"
        @change="handleFileSelect"
        :disabled="uploading"
        ref="fileInput"/>
      <div class="dropzone__content">
        <span class="dropzone__text">
          {{ uploading ? "Nahrávání..." : "Klikněte nebo přetáhněte fotografii" }}
        </span>
      </div>
    </label>

    <div v-if="preview" class="upload__preview preview">
      <img :src="preview" alt="Náhled" class="preview__image" />
      <div class="preview__actions">
        <button
          class="btn btn--secondary"
          @click="clearPreview"
          :disabled="uploading">
          Zrušit
        </button>
        <button
          class="btn btn--primary"
          @click="upload"
          :disabled="uploading">
          {{ uploading ? "Nahrávání..." : "Nahrát" }}
        </button>
      </div>
    </div>

    <div v-if="success" class="upload__message upload__message--success">
      <span>Fotografie byla úspěšně nahrána!</span>
    </div>

    <div v-if="error" class="upload__message upload__message--error">
      {{ error }}
    </div>
  </div>
</template>

<script setup>
import { ref } from "vue";
import { uploadPhoto } from "../services/photos";

const MAX_FILE_SIZE = 2 * 1024 * 1024; // 2 MB

const fileInput = ref(null);
const selectedFile = ref(null);
const preview = ref(null);
const uploading = ref(false);
const success = ref(false);
const error = ref("");
const dragging = ref(false);

function handleFileSelect(e) {
  const file = e.target.files?.[0];
  if (file) selectFile(file);
}

function handleDrop(e) {
  dragging.value = false;
  const file = e.dataTransfer.files?.[0];
  if (file) {
    selectFile(file);
  }
}

function validateFile(file) {
  if (!file.type.startsWith("image/")) {
    error.value = "Soubor musí být obrázek";
    return false;
  }

  if (file.size > MAX_FILE_SIZE) {
    error.value = `Soubor je příliš velký. Maximální velikost je 2 MB.`;
    return false;
  }

  return true;
}

function selectFile(file) {
  if(!validateFile(file))
  {
    return;
  }
  selectedFile.value = file;
  preview.value = URL.createObjectURL(file);
  success.value = false;
  error.value = "";
}

function clearPreview() {
  if (preview.value) URL.revokeObjectURL(preview.value);
  selectedFile.value = null;
  preview.value = null;
  if (fileInput.value) fileInput.value.value = "";
}

async function upload() {
  if (!selectedFile.value) return;

  uploading.value = true;
  error.value = "";

  try {
    await uploadPhoto(selectedFile.value);
    success.value = true;
    clearPreview();
  } catch (err) {
    console.error("Chyba při nahrávání:", err);
    error.value = "Nepodařilo se nahrát fotografii";
  } finally {
    uploading.value = false;
  }
}
</script>

<style scoped>
.upload {
  max-width: 600px;
  margin: 0 auto;
  padding: 2rem;
}

.upload__title {
  margin-bottom: 1.5rem;
  text-align: center;
}

.upload__preview {
  margin-top: 2rem;
}

.upload__message {
  margin-top: 2rem;
  padding: 1.5rem;
  border-radius: 8px;
  text-align: center;
}

.upload__message--success {
  background: var(--color-success);
  display: flex;
  flex-direction: column;
  gap: 1rem;
  align-items: center;
}

.upload__message--error {
  background: var(--color-danger);
}

.dropzone {
  display: flex;
  justify-content: center;
  align-items: center;
  border: 2px dashed var(--color-border-light);
  border-radius: 8px;
  padding: 3rem;
  cursor: pointer;
  background: var(--color-bg-secondary);
}

.dropzone:hover,
.dropzone--active {
  border-color: var(--color-primary);
  background: var(--color-bg-tertiary);
}

.dropzone__input {
  display: none;
}

.dropzone__content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.75rem;
  color: var(--color-text-muted);
}

.dropzone__icon {
  font-size: 3rem;
}

.dropzone__text {
  font-size: 1rem;
}

.preview {
  text-align: center;
}

.preview__title {
  margin-bottom: 1rem;
  color: var(--color-text-muted);
}

.preview__image {
  max-width: 100%;
  max-height: 400px;
  border-radius: 8px;
  object-fit: contain;
}

.preview__actions {
  display: flex;
  justify-content: center;
  gap: 1rem;
  margin-top: 1.5rem;
}
</style>
