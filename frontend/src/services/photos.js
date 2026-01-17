import api, { UrlBase } from "./api";

export async function fetchPhotos() {
  const res = await api.get("/api/Photo");
  return res.data || [];
}

export async function fetchPhoto(id) {
  const res = await api.get(`/api/Photo/${id}`);
  return res.data;
}

export async function uploadPhoto(file) {
  const fd = new FormData();
  fd.append("photo", file);

  const res = await api.post("/api/Photo", fd, {
    headers: { "Content-Type": "multipart/form-data" },
  });

  return res.data;
}

export async function deletePhoto(id) {
  await api.delete(`/api/Photo/${id}`);
}

export async function getBlobById(blobId) {
  const res = await api.get(`/api/Photo/blob/${blobId}`, {
    responseType: "blob", 
  });
  return URL.createObjectURL(res.data);
}
