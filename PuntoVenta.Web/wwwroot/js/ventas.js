(() => {
    const formulario = document.getElementById("form-venta");
    const lineas = document.getElementById("lineas-venta");
    const catalogo = JSON.parse(document.getElementById("catalogo-venta").textContent);
    const productos = new Map(catalogo.map(p => [String(p.id), p]));
    const formato = new Intl.NumberFormat("es-DO", { style: "currency", currency: "DOP" });
    const total = document.getElementById("total-venta");
    const plantilla = lineas.rows[0].cloneNode(true);
    const confirmar = formulario.querySelector("button[type=submit]");
    const confirmacionDisponible = !confirmar.disabled;

    function actualizar() {
        let importe = 0;
        for (const [indice, fila] of Array.from(lineas.rows).entries()) {
            for (const campo of fila.querySelectorAll("[data-campo]")) {
                campo.name = `Lineas[${indice}].${campo.dataset.campo}`;
                campo.id = `Lineas_${indice}__${campo.dataset.campo}`;
            }

            const producto = productos.get(fila.querySelector("select").value);
            const cantidad = fila.querySelector("input").valueAsNumber;
            const subtotal = producto && Number.isInteger(cantidad) && cantidad > 0
                ? producto.precio * cantidad
                : 0;

            fila.querySelector("[data-precio]").textContent = producto ? formato.format(producto.precio) : "—";
            fila.querySelector("[data-stock]").textContent = producto ? `Disponible: ${producto.stock}` : "";
            fila.querySelector("[data-subtotal]").textContent = producto ? formato.format(subtotal) : "—";
            fila.querySelector("[data-quitar]").disabled = lineas.rows.length === 1;
            importe += subtotal;
        }

        total.value = formato.format(importe);
    }

    document.getElementById("agregar-linea").addEventListener("click", () => {
        const nueva = plantilla.cloneNode(true);
        nueva.querySelector("select").value = "";
        nueva.querySelector("input").value = "1";
        for (const campo of nueva.querySelectorAll(".input-validation-error")) {
            campo.classList.remove("input-validation-error");
        }

        lineas.append(nueva);
        actualizar();
        nueva.querySelector("select").focus();
    });

    lineas.addEventListener("click", evento => {
        const quitar = evento.target.closest("[data-quitar]");
        if (quitar && lineas.rows.length > 1) {
            quitar.closest("tr").remove();
            actualizar();
        }
    });

    lineas.addEventListener("input", actualizar);
    formulario.addEventListener("submit", () => {
        confirmar.disabled = true;
    });
    window.addEventListener("pageshow", evento => {
        if (evento.persisted) {
            confirmar.disabled = !confirmacionDisponible;
        }
    });

    actualizar();
})();
