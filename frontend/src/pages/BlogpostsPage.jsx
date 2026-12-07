import { useEffect, useState } from "react";
import { useAuth } from "../auth/AuthContext.jsx";
import { createBlogpost } from "../api/blogposts.js";
import BlogpostCard from "../components/BlogpostCard.jsx";
import BlogpostForm from "../components/BlogpostForm.jsx";

export default function BlogpostsPage() {
  const { canEdit } = useAuth();

  const [blogposts, setBlogposts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);
  const [showForm, setShowForm] = useState(false);
  const [formKey, setFormKey] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlogposts() {
      try {
        const response = await fetch("/api/blogposts", {
          signal: controller.signal
        });

        if (!response.ok) {
          throw new Error("Blogposts ophalen mislukt.");
        }

        const data = await response.json();

        if (!controller.signal.aborted) {
          setBlogposts(data);
        }
      } catch (err) {
        if (!controller.signal.aborted) setError(err.message);
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    }

    loadBlogposts();

    return () => controller.abort();
  }, []);

  async function handleCreate(values) {
    setSaving(true);

    try {
      await createBlogpost(values);

      const response = await fetch("/api/blogposts");

      if (!response.ok) {
        throw new Error("Opgeslagen, maar lijst ophalen mislukt.");
      }

      setBlogposts(await response.json());
      setShowForm(false);
      setFormKey((key) => key + 1);
    } finally {
      setSaving(false);
    }
  }

  return (
    <section className="blog-overview">
      <h1>Blog</h1>

      {canEdit && (
        <div className="editor-panel">
          <button
            type="button"
            onClick={() => setShowForm(!showForm)}
          >
            {showForm ? "Annuleren" : "Nieuwe blogpost"}
          </button>

          {showForm && (
            <>
              <h2>Blogpost toevoegen</h2>
              <BlogpostForm
                key={formKey}
                onSave={handleCreate}
                busy={saving}
              />
            </>
          )}
        </div>
      )}

      {loading && <p>Blogposts laden...</p>}
      {error && <p role="alert">{error}</p>}

      {!loading && !error && blogposts.length === 0 && (
        <p>Er zijn nog geen blogposts.</p>
      )}

      {!loading && !error && blogposts.map((blogpost) => (
        <BlogpostCard
          key={blogpost.id}
          blogpost={blogpost}
        />
      ))}
    </section>
  );
}
