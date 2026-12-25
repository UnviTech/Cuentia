// Se carga en <head>, antes de pintar nada, para que la página no parpadee con otro tema.
(() => {
    const clave = "cuentia.tema";
    const raiz = document.documentElement;

    const aplicar = id => {
        raiz.dataset.tema = id;
        // el navegador del móvil pinta su barra con el fondo del tema
        const barra = document.querySelector("meta[name=theme-color]");
        if (barra) barra.content = getComputedStyle(raiz).getPropertyValue("--fondo").trim();
    };

    window.tema = {
        actual: () => raiz.dataset.tema,

        // el tema nuevo se abre en círculo desde el punto donde se ha elegido
        poner: (id, x, y) => {
            localStorage.setItem(clave, id);
            if (!document.startViewTransition || matchMedia("(prefers-reduced-motion: reduce)").matches)
                return aplicar(id);

            raiz.style.setProperty("--desde", `${x}px ${y}px`);
            document.startViewTransition(() => aplicar(id));
        }
    };

    // sin elección previa se respeta si el sistema está en oscuro
    aplicar(localStorage.getItem(clave) ?? (matchMedia("(prefers-color-scheme: dark)").matches ? "verbena" : "original"));
})();
