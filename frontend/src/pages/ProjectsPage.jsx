import { useEffect, useState } from "react";
import { useAuth } from "../auth/AuthContext.jsx";
import { createProject } from "../api/projects.js";
import ProjectCard from "../components/ProjectCard.jsx";
import ProjectForm from "../components/ProjectForm.jsx";

export default function ProjectsPage() {
  const { canEdit } = useAuth();

  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);
  const [showForm, setShowForm] = useState(false);
  const [formKey, setFormKey] = useState(0);
  const [category, setCategory] = useState("Alles");
  const [sortAlphabetically, setSortAlphabetically] = useState(false);

  const categories = [...new Set(projects.map((project) => project.categorie))].sort();
  const filteredProjects = category === "Alles"
    ? projects
    : projects.filter((project) => project.categorie === category);
  const visibleProjects = sortAlphabetically
    ? [...filteredProjects].sort((a, b) => a.titel.localeCompare(b.titel, "nl"))
    : filteredProjects;

  useEffect(() => {
    const controller = new AbortController();

    async function loadProjects() {
      try {
        const response = await fetch("/api/projects", {
          signal: controller.signal
        });

        if (!response.ok) {
          throw new Error("Projecten ophalen mislukt.");
        }

        const data = await response.json();

        if (!controller.signal.aborted) {
          setProjects(data);
        }
      } catch (err) {
        if (!controller.signal.aborted) {
          setError(err.message);
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadProjects();

    return () => controller.abort();
  }, []);

  async function handleCreate(project) {
    setSaving(true);

    try {
      await createProject(project);

      // Opnieuw laden zodat we de echte databasegegevens zien.
      const listResponse = await fetch("/api/projects");

      if (!listResponse.ok) {
        throw new Error("Project opgeslagen, maar lijst ophalen mislukt.");
      }

      const data = await listResponse.json();
      setProjects(data);
      setShowForm(false);
      setFormKey((key) => key + 1);
    } finally {
      setSaving(false);
    }
  }

  return (
    <section>
      <h1>Projecten</h1>
      <p>Hieronder staan projecten waar ik aan heb gewerkt.</p>

      {canEdit && (
        <div className="editor-panel">
          <button
            type="button"
            onClick={() => setShowForm(!showForm)}
          >
            {showForm ? "Annuleren" : "Nieuw project"}
          </button>

          {showForm && (
            <>
              <h2>Project toevoegen</h2>
              <ProjectForm
                key={formKey}
                onSave={handleCreate}
                busy={saving}
              />
            </>
          )}
        </div>
      )}

      {loading && <p>Projecten laden...</p>}
      {error && <p role="alert">{error}</p>}

      {!loading && !error && projects.length === 0 && (
        <p>Er zijn nog geen projecten.</p>
      )}

      {!loading && !error && projects.length > 0 && (
        <>
          <div className="project-control">
            <label htmlFor="project-category">Filter op categorie:</label>
            <select id="project-category" value={category} onChange={(e) => setCategory(e.target.value)}>
              <option value="Alles">Alles</option>
              {categories.map((name) => <option key={name} value={name}>{name}</option>)}
            </select>
          </div>
          <div className="project-control">
            <span>Sorteer projecten:</span>
            <button type="button" aria-pressed={sortAlphabetically} onClick={() => setSortAlphabetically(true)}>
              Sorteer A-Z
            </button>
          </div>
          {visibleProjects.length === 0 && <p>Geen projecten in deze categorie.</p>}
          <div className="project-grid" aria-label="Projectenlijst">
            {visibleProjects.map((project) => <ProjectCard key={project.id} project={project} />)}
          </div>
        </>
      )}
    </section>
  );
}
