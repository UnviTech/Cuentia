// <dialog> ya atrapa el foco y se cierra con Escape; Blazor solo necesita poder abrirlo y cerrarlo
window.hoja = {
    abrir: dialog => dialog.showModal(),
    abierta: dialog => dialog.open,
    cerrar: dialog => dialog.close()
};
