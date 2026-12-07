import { useState } from "react";

export default function ProjectForm({ initialValues = {}, onSave, busy = false }) {
  const [titel, setTitel] = useState(initialValues.titel ?? "");
  const [beschrijving, setBeschrijving] = useState(initialValues.beschrijving ?? "");
  const [categorie, setCategorie] = useState(initialValues.categorie ?? "");
  const [gitHubUrl, setGitHubUrl] = useState(initialValues.gitHubUrl ?? "");
  const [datum, setDatum] = useState(initialValues.datum?.slice(0, 10) ?? "");
  const [error, setError] = useState("");

  async function handleSubmit(event) {
    event.preventDefault();
    if (!titel.trim() || !beschrijving.trim() || !categorie.trim() || !gitHubUrl.trim() || !datum) {
      setError("Vul alle verplichte velden in.");
      return;
    }
    setError("");
    try {
      // Behoud bij bewerken de volledige datumwaarde als alleen andere velden veranderen.
      const savedDate = datum === initialValues.datum?.slice(0, 10)
        ? initialValues.datum
        : `${datum}T00:00:00`;
      await onSave({
        titel: titel.trim(),
        beschrijving: beschrijving.trim(),
        categorie: categorie.trim(),
        gitHubUrl: gitHubUrl.trim(),
        datum: savedDate
      });
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <form className="portfolio-form" onSubmit={handleSubmit}>
      <div>
        <label htmlFor="project-titel">Titel</label>
        <input id="project-titel" value={titel} onChange={(e) => setTitel(e.target.value)}
          maxLength={200} required />
      </div>
      <div>
        <label htmlFor="project-beschrijving">Beschrijving</label>
        <textarea id="project-beschrijving" value={beschrijving}
          onChange={(e) => setBeschrijving(e.target.value)} maxLength={4000} required />
      </div>
      <div>
        <label htmlFor="project-categorie">Categorie</label>
        <input id="project-categorie" value={categorie}
          onChange={(e) => setCategorie(e.target.value)} maxLength={100} required />
      </div>
      <div>
        <label htmlFor="project-github">GitHub-URL</label>
        <input id="project-github" type="url" value={gitHubUrl}
          onChange={(e) => setGitHubUrl(e.target.value)} maxLength={2048} required />
      </div>
      <div>
        <label htmlFor="project-datum">Datum</label>
        <input id="project-datum" type="date" value={datum}
          onChange={(e) => setDatum(e.target.value)} required />
      </div>
      <button type="submit" disabled={busy}>
        {busy ? "Bezig..." : "Project opslaan"}
      </button>
      {error && <p role="alert">{error}</p>}
    </form>
  );
}
