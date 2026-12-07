import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import { useAuth } from "../auth/AuthContext.jsx";
import {
  updateBlogpost,
  deleteBlogpost
} from "../api/blogposts.js";
import BlogpostForm from "../components/BlogpostForm.jsx";

export default function BlogpostPage() {
  const { blogpostId } = useParams();
  const navigate = useNavigate();
  const { canEdit } = useAuth();

  const [blogpost, setBlogpost] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [notFound, setNotFound] = useState(false);
  const [editing, setEditing] = useState(false);
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlogpost() {
      setLoading(true);
      setError("");
      setNotFound(false);

      try {
        const response = await fetch(
          `/api/blogposts/${blogpostId}`,
          { signal: controller.signal }
        );

        if (response.status === 404) {
          if (!controller.signal.aborted) setNotFound(true);
          return;
        }

        if (!response.ok) {
          throw new Error("Blogpost ophalen mislukt.");
        }

        const data = await response.json();

        if (!controller.signal.aborted) setBlogpost(data);
      } catch (err) {
        if (!controller.signal.aborted) setError(err.message);
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    }

    loadBlogpost();

    return () => controller.abort();
  }, [blogpostId]);

  async function handleUpdate(values) {
    setBusy(true);

    try {
      await updateBlogpost(blogpostId, values);

      const response = await fetch(
        `/api/blogposts/${blogpostId}`
      );

      if (!response.ok) {
        throw new Error("Bijgewerkt, maar ophalen mislukt.");
      }

      setBlogpost(await response.json());
      setEditing(false);
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete() {
    const confirmed = window.confirm(
      "Weet je zeker dat je deze blogpost wilt verwijderen?"
    );

    if (!confirmed) return;

    setBusy(true);
    setError("");

    try {
      await deleteBlogpost(blogpostId);
      navigate("/blogposts");
    } catch (err) {
      setError(err.message);
      setBusy(false);
    }
  }

  if (loading) return <p>Blogpost laden...</p>;

  if (notFound) {
    return (
      <section>
        <p>Blogpost niet gevonden.</p>
        <Link to="/blogposts">Terug naar blogposts</Link>
      </section>
    );
  }

  if (!blogpost) {
    return (
      <p role="alert">{error || "Blogpost niet beschikbaar."}</p>
    );
  }

  return (
    <section>
      <h1>{blogpost.titel}</h1>

      <p className="content-text">{blogpost.inhoud}</p>

      {blogpost.publicatiedatum && (
        <p>
          Publicatiedatum:{" "}
          {new Date(blogpost.publicatiedatum).toLocaleDateString("nl-NL")}
        </p>
      )}

      {canEdit && (
        <div className="editor-panel">
          <button
            type="button"
            onClick={() => setEditing(!editing)}
            disabled={busy}
          >
            {editing ? "Annuleren" : "Bewerken"}
          </button>

          {" "}

          <button
            type="button"
            onClick={handleDelete}
            disabled={busy}
          >
            {busy ? "Bezig..." : "Verwijderen"}
          </button>

          {editing && (
            <BlogpostForm
              key={blogpost.id}
              initialValues={blogpost}
              onSave={handleUpdate}
              busy={busy}
            />
          )}
        </div>
      )}

      {error && <p role="alert">{error}</p>}

      <p>
        <Link to="/blogposts">Terug naar blogposts</Link>
      </p>
    </section>
  );
}
