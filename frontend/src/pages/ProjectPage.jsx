import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import { useAuth } from "../auth/AuthContext.jsx";
import {
  updateProject,
  deleteProject
} from "../api/projects.js";
import ProjectForm from "../components/ProjectForm.jsx";

export default function ProjectPage() {
  const { projectId } = useParams();
  const navigate = useNavigate();
  const { canEdit } = useAuth();

  const [project, setProject] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [notFound, setNotFound] = useState(false);
  const [editing, setEditing] = useState(false);
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    const controller = new AbortController();

    async function loadProject() {
      setLoading(true);
      setError("");
      setNotFound(false);

      try {
        const response = await fetch(
          `/api/projects/${projectId}`,
          { signal: controller.signal }
        );

        if (response.status === 404) {
          if (!controller.signal.aborted) setNotFound(true);
          return;
        }

        if (!response.ok) {
          throw new Error("Project ophalen mislukt.");
        }

        const data = await response.json();

        if (!controller.signal.aborted) setProject(data);
      } catch (err) {
        if (!controller.signal.aborted) setError(err.message);
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    }

    loadProject();

    return () => controller.abort();
  }, [projectId]);

  async function handleUpdate(values) {
    setBusy(true);

    try {
      await updateProject(projectId, values);

      const response = await fetch(`/api/projects/${projectId}`);

      if (!response.ok) {
        throw new Error("Bijgewerkt, maar ophalen mislukt.");
      }

      setProject(await response.json());
      setEditing(false);
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete() {
    const confirmed = window.confirm(
      "Weet je zeker dat je dit project wilt verwijderen?"
    );

    if (!confirmed) return;

    setBusy(true);
    setError("");

    try {
      await deleteProject(projectId);
      navigate("/projects");
    } catch (err) {
      setError(err.message);
      setBusy(false);
    }
  }

  if (loading) return <p>Project laden...</p>;

  if (notFound) {
    return (
      <section>
        <p>Project niet gevonden.</p>
        <Link to="/projects">Terug naar projecten</Link>
      </section>
    );
  }

  if (!project) {
    return <p role="alert">{error || "Project niet beschikbaar."}</p>;
  }

  return (
    <section>
      <h1>{project.titel}</h1>

      <p className="content-text">{project.beschrijving}</p>
      <p className="project-category">Categorie: {project.categorie}</p>
      {project.gitHubUrl && (
        <p><a href={project.gitHubUrl} target="_blank" rel="noopener noreferrer">Bekijk op GitHub</a></p>
      )}
      {project.datum && (
        <p className="post-date">Datum: {new Date(project.datum).toLocaleDateString("nl-NL")}</p>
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
            <ProjectForm
              key={project.id}
              initialValues={project}
              onSave={handleUpdate}
              busy={busy}
            />
          )}
        </div>
      )}

      {error && <p role="alert">{error}</p>}

      <p>
        <Link to="/projects">Terug naar projecten</Link>
      </p>
    </section>
  );
}
