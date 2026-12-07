import DailyQuote from "../components/DailyQuote.jsx";

export default function HomePage() {
  return (
    <>
      <h1>WPFW Portfolio</h1>
      <p>Welkom op mijn persoonlijke portfolio.</p>
      <section aria-labelledby="about-heading">
        <h2 id="about-heading">Wie ben ik?</h2>
        <div className="about-content">
          <img
            src="/images/mahmoud-ali.jpeg"
            alt="Foto van Mahmoud Ali"
            width="180"
            height="244"
          />
          <div>
              <p>Mijn naam is Mahmoud Ali. Ik ben koerd en geboren in Syrie. mijn eerste onderwijs heb ik in het Arabisch gevolgd. Daarna heb ik de middelbare school in Turkije gedaan, waar ik onderwijs in het Turks heb gevolgd.</p>
              <p>Na mijn komst naar Nederland heb ik twee jaar het Taalschakeltraject aan De Haagse Hogeschool gevolgd. Daar heb ik Nederlands, wiskunde B en Engels geleerd. Ik heb ook het Cambridge English-examen gehaald en het vereiste niveau voor een hbo-opleiding in het Nederlands behaald.</p>
              <p>Nu ben ik tweedejaarsstudent HBO-ICT aan De Haagse Hogeschool. Ik leer websites maken en ik vind webontwikkeling erg interessant. In deze portfolio laat ik mijn projecten en blogberichten zien.</p>
          </div>
        </div>
      </section>
      <DailyQuote />
    </>
  );
}
