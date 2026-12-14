import { fetchWithCsrf } from "./client.js";

// Yeni kullanıcı kaydı
export async function register(email, password) {
  const response = await fetchWithCsrf("/auth/register", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify({ email, password })
  });

  if (!response.ok) {
    throw new Error("Registreren mislukt.");
  }

  return response;
}

// Kullanıcı girişi
export async function login(email, password) {
  const response = await fetchWithCsrf("/identity/login?useCookies=true", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    credentials: "include",
    body: JSON.stringify({ email, password })
  });

  if (!response.ok) {
    throw new Error("Inloggen mislukt.");
  }

  return response;
}
// Giriş yapan kullanıcının bilgilerini getirir
export async function getCurrentUser() {
  const response = await fetchWithCsrf("/auth/me", {
    credentials: "include"
  });

  // Kullanıcı giriş yapmamışsa
  if (response.status === 401) {
    return null;
  }

  if (!response.ok) {
    throw new Error("Gebruikersgegevens ophalen mislukt.");
  }

  return await response.json();
}

// Kullanıcının oturumunu kapatır
export async function logout() {
  const response = await fetchWithCsrf("/auth/logout", {
    method: "POST",
    credentials: "include"
  });

  if (!response.ok) {
    throw new Error("Uitloggen mislukt.");
  }
}