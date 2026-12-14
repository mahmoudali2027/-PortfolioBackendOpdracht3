import { fetchWithCsrf } from "./client.js";


async function request(url, options = {}) {
  const response = await fetchWithCsrf(url, {
    credentials: "include",
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...options.headers
    }
  });

  if (response.status === 401) {
    throw new Error("Log eerst in.");
  }

  if (response.status === 403) {
    throw new Error("Je hebt geen toestemming.");
  }

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `HTTP-fout: ${response.status}`);
  }

  if (response.status === 204) return null;

  const text = await response.text();
  return text ? JSON.parse(text) : null;
}

export function createProject(project) {
  return request("/api/projects", {
    method: "POST",
    body: JSON.stringify(project)
  });
}

export function updateProject(id, project) {
  return request(`/api/projects/${id}`, {
    method: "PUT",
    body: JSON.stringify(project)
  });
}

export function deleteProject(id) {
  return request(`/api/projects/${id}`, {
    method: "DELETE"
  });
}
