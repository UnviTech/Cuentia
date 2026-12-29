// Se carga en <head>: decide el idioma antes de que arranque la app, que lo lee con idioma.actual().
(() => {
    const clave = "cuentia.idioma";
    const idiomas = ["es", "en", "ca"];

    // sin elección previa manda el navegador; si no está entre los disponibles, español
    const elegido = localStorage.getItem(clave);
    const actual = idiomas.includes(elegido) ? elegido
        : navigator.languages.map(x => x.slice(0, 2).toLowerCase()).find(x => idiomas.includes(x)) ?? "es";
    document.documentElement.lang = actual;

    // lo que se ve antes de que cargue la app, o cuando falla, no puede salir de Texts.resx
    const textos = {
        en: { abriendo: "Opening Cuentia…", fallo: "The page has failed and can't continue.", recargar: "Reload" },
        ca: { abriendo: "S'està obrint Cuentia…", fallo: "La pàgina ha fallat i no pot continuar.", recargar: "Torna a carregar" }
    };

    window.idioma = {
        actual: () => actual,
        poner: id => localStorage.setItem(clave, id),
        traducir: () => document.querySelectorAll("[data-texto]").forEach(x => x.textContent = textos[actual]?.[x.dataset.texto] ?? x.textContent)
    };
})();
