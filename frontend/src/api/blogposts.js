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

export function createBlogpost(blogpost) {
  return request("/api/blogposts", {
    method: "POST",
    body: JSON.stringify(blogpost)
  });
}

export function updateBlogpost(id, blogpost) {
  return request(`/api/blogposts/${id}`, {
    method: "PUT",
    body: JSON.stringify(blogpost)
  });
}

export function deleteBlogpost(id) {
  return request(`/api/blogposts/${id}`, {
    method: "DELETE"
  });
}
