import { Link } from "react-router";

export default function ProjectCard({ project }) {
  return (
    <article className="project-card">
      <h2>{project.titel}</h2>

      <p>{project.beschrijving}</p>

      <p className="project-category">{project.categorie}</p>

      <Link to={`/projects/${project.id}`}>
        Bekijk project
      </Link>
    </article>
  );
}
