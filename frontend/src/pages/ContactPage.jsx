import { useState } from "react";

export default function ContactPage() {
  const [values, setValues] = useState({ naam: "", email: "", bericht: "" });
  const [errors, setErrors] = useState({});
  const [status, setStatus] = useState("");

  function handleChange(event) {
    const { name, value } = event.target;
    setValues((current) => ({ ...current, [name]: value }));
    setStatus("");
  }

  function handleSubmit(event) {
    event.preventDefault();
    const form = event.currentTarget;
    const messages = {
      naam: "Vul minimaal 2 tekens in.",
      email: "Vul een geldig e-mailadres in.",
      bericht: "Schrijf minimaal 10 tekens."
    };
    const nextErrors = {};
    for (const name of Object.keys(messages)) {
      const input = form.elements.namedItem(name);
      const tooShort = input.minLength > 0 && input.value.length < input.minLength;
      if (!input.checkValidity() || tooShort) {
        nextErrors[name] = messages[name];
      }
    }
    setErrors(nextErrors);
    if (Object.keys(nextErrors).length > 0) {
      setStatus("Er zijn nog fouten in het formulier.");
      return;
    }
    setStatus("Het formulier is geldig. Er is geen bericht verzonden: deze demo heeft geen e-mailservice.");
    setValues({ naam: "", email: "", bericht: "" });
  }

  return (
    <section>
      <h1>Contact</h1>
      <p>Vul het formulier in om je bericht te controleren.</p>
      <p id="contact-notice" className="form-notice">
        Dit is een demonstratie van formuliervalidatie. Het formulier verstuurt geen e-mail.
      </p>
      <form className="contact-form" noValidate onSubmit={handleSubmit} aria-describedby="contact-notice">
        <div className="form-field">
          <label htmlFor="naam">Naam</label>
          <input id="naam" name="naam" type="text" required minLength={2}
            value={values.naam} onChange={handleChange}
            aria-describedby="naam-error" aria-invalid={Boolean(errors.naam)} />
          <span id="naam-error" className="form-error" role="alert">{errors.naam}</span>
        </div>
        <div className="form-field">
          <label htmlFor="email">E-mail</label>
          <input id="email" name="email" type="email" required
            value={values.email} onChange={handleChange}
            aria-describedby="email-error" aria-invalid={Boolean(errors.email)} />
          <span id="email-error" className="form-error" role="alert">{errors.email}</span>
        </div>
        <div className="form-field">
          <label htmlFor="bericht">Bericht</label>
          <textarea id="bericht" name="bericht" required minLength={10}
            value={values.bericht} onChange={handleChange}
            aria-describedby="bericht-error" aria-invalid={Boolean(errors.bericht)} />
          <span id="bericht-error" className="form-error" role="alert">{errors.bericht}</span>
        </div>
        <button type="submit">Controleer bericht</button>
        <div className="form-status" role="status">{status}</div>
      </form>
    </section>
  );
}
