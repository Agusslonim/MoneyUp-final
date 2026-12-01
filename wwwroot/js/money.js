// Formato argentino para los montos de movimientos y metas.
function formatearMonto(texto) {
    const limpio = texto.replace(/\./g, "").replace(/[^0-9,]/g, "");
    const partes = limpio.split(",");
    const entero = partes[0];
    let agrupado = "";
    for (let i = 0; i < entero.length; i++) {
        if (i > 0 && (entero.length - i) % 3 === 0) agrupado += ".";
        agrupado += entero[i];
    }
    if (partes.length > 1) return agrupado + "," + partes.slice(1).join("").slice(0, 2);
    return agrupado;
}

document.addEventListener("beforeinput", event => {
    const campo = event.target;
    if (!campo.matches || !campo.matches("input[data-money]")) return;
    if (event.inputType === "insertText" && event.data && !/^[0-9,]$/.test(event.data)) {
        event.preventDefault();
    }
});

document.addEventListener("input", event => {
    const campo = event.target;
    if (!campo.matches || !campo.matches("input[data-money]")) return;
    const anterior = campo.value;
    const cursor = campo.selectionStart ?? anterior.length;
    const caracteresAntes = anterior.slice(0, cursor).replace(/[^0-9,]/g, "").length;
    const nuevo = formatearMonto(anterior);
    if (anterior === nuevo) return;
    campo.value = nuevo;
    let posicion = 0;
    let encontrados = 0;
    while (posicion < nuevo.length && encontrados < caracteresAntes) {
        if (/[0-9,]/.test(nuevo[posicion])) encontrados++;
        posicion++;
    }
    campo.setSelectionRange(posicion, posicion);
});
