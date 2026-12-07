import { useState } from "react";
import { Link, NavLink, Routes, Route } from "react-router";
import { useAuth } from "./auth/AuthContext.jsx";
import { logout } from "./api/auth.js";
import HomePage from "./pages/HomePage.jsx";
import ContactPage from "./pages/ContactPage.jsx";
import ProjectsPage from "./pages/ProjectsPage.jsx";
import ProjectPage from "./pages/ProjectPage.jsx";
import BlogpostsPage from "./pages/BlogpostsPage.jsx";
import BlogpostPage from "./pages/BlogpostPage.jsx";
import LoginPage from "./pages/LoginPage.jsx";
import RegisterPage from "./pages/RegisterPage.jsx";

export default function App() {
  const { user, loading, canEdit, refreshUser } = useAuth();
  const [logoutError, setLogoutError] = useState("");

  async function handleLogout() {
    setLogoutError("");
    try {
      await logout();
      await refreshUser();
    } catch {
      setLogoutError("Uitloggen mislukt.");
    }
  }

  return (
    <>
      <a className="skip-link" href="#main-content">Ga naar inhoud</a>
      <header className="site-header">
        <nav aria-label="Hoofdnavigatie">
          <NavLink to="/" end>Wie ben ik?</NavLink>
          <NavLink to="/projects">Projecten</NavLink>
          <NavLink to="/blogposts">Blog</NavLink>
          <NavLink to="/contact">Contact</NavLink>
        </nav>

        <div className="account-bar" aria-live="polite">
          {loading ? (
            <span>Gebruiker controleren...</span>
          ) : user ? (
            <>
              <span className="account-details">
                Ingelogd als: {user.email} | Rol: {user.roles.join(", ")}
              </span>
              <button type="button" className="text-button" onClick={handleLogout}>
                Uitloggen
              </button>
            </>
          ) : (
            <>
              <NavLink to="/login">Inloggen</NavLink>
              <NavLink to="/register">Registreren</NavLink>
            </>
          )}
        </div>
        {canEdit && <p className="permission-note">Je hebt rechten om inhoud te beheren.</p>}
        {logoutError && <p role="alert">{logoutError}</p>}
      </header>

      <main id="main-content" className="portfolio">
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/contact" element={<ContactPage />} />
          <Route path="/projects" element={<ProjectsPage />} />
          <Route path="/projects/:projectId" element={<ProjectPage />} />
          <Route path="/blogposts" element={<BlogpostsPage />} />
          <Route path="/blogposts/:blogpostId" element={<BlogpostPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="*" element={
            <section>
              <h1>Pagina niet gevonden</h1>
              <Link to="/">Terug naar Wie ben ik?</Link>
            </section>
          } />
        </Routes>
      </main>
      <footer className="site-footer"><p>WPFW</p></footer>
    </>
  );
}
