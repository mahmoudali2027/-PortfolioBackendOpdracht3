import { Link } from "react-router";

export default function BlogpostCard({ blogpost }) {
  const wordCount = blogpost.inhoud.trim().split(/\s+/).filter(Boolean).length;
  const readingMinutes = Math.max(1, Math.ceil(wordCount / 200));

  return (
    <article className="blogpost-card">
      <h2><Link to={`/blogposts/${blogpost.id}`}>{blogpost.titel}</Link></h2>
      <p className="reading-time">{readingMinutes} MIN READ</p>
      {blogpost.publicatiedatum && (
        <p className="post-date">
          Publicatiedatum: {new Date(blogpost.publicatiedatum).toLocaleDateString("nl-NL")}
        </p>
      )}
    </article>
  );
}
