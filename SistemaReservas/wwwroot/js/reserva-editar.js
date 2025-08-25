$(document).ready(function () {

    const form = $("#formEditarReserva");
    const urlBuscarClientes = form.data("url-buscar-clientes");
    const urlBuscarHabitaciones = form.data("url-buscar-habitaciones");
    const urlBuscarProductos = form.data("url-buscar-productos");
    const urlCargarFormCliente = form.data("url-cargar-form-cliente");

    // --- FUNCIONES AUXILIARES ---

    function agregarFilaHabitacion(id, texto, precio) {
        let noches = calcularNoches();
        let subtotalHabitacion = precio * noches;

        let fila = `<tr data-id="${id}" data-precio="${precio}">
                        <td>${texto}</td>
                        <td>S/ ${precio.toFixed(2)}</td>
                        <td class="subtotal-habitacion">S/ ${subtotalHabitacion.toFixed(2)}</td>
                        <td><button type="button" class="btn btn-sm btn-danger btn-eliminar-item"><i class="bi bi-trash3"></i></button></td>
                    </tr>`;
        $("#tablaHabitaciones").append(fila);
    }

    function agregarFilaProducto(id, nombre, cantidad, precio) {
        let filaExistente = $(`#tablaProductos tr[data-id="${id}"]`);
        if (filaExistente.length > 0) {
            let inputCantidad = filaExistente.find(".cantidad-producto");
            let nuevaCantidad = parseInt(inputCantidad.val()) + cantidad;
            inputCantidad.val(nuevaCantidad).trigger('input');
        } else {
            let fila = `<tr data-id="${id}" data-precio="${precio}">
                            <td>${nombre}</td>
                            <td><input type="number" value="${cantidad}" min="1" class="form-control form-control-sm cantidad-producto" style="width: 70px;"></td>
                            <td class="precio-total-producto">S/ ${(precio * cantidad).toFixed(2)}</td>
                            <td><button type="button" class="btn btn-sm btn-danger btn-eliminar-item"><i class="bi bi-trash3"></i></button></td>
                        </tr>`;
            $("#tablaProductos").append(fila);
        }
    }

    function calcularNoches() {
        let checkin = $("#FechaCheckIn").val();
        let checkout = $("#FechaCheckOut").val();
        if (checkin && checkout) {
            let fechaInicio = new Date(checkin);
            let fechaFin = new Date(checkout);
            if (fechaFin > fechaInicio) {
                let diffTiempo = fechaFin.getTime() - fechaInicio.getTime();
                return Math.ceil(diffTiempo / (1000 * 3600 * 24));
            }
        }
        return 0;
    }

    function actualizarTotal() {
        let subtotal = 0;
        let noches = calcularNoches();
        $("#numNoches").text(noches);

        $("#tablaHabitaciones tr").each(function () {
            let precioNoche = parseFloat($(this).data("precio"));
            let subtotalHabitacion = precioNoche * noches;
            $(this).find(".subtotal-habitacion").text("S/ " + subtotalHabitacion.toFixed(2));
            subtotal += subtotalHabitacion;
        });

        $("#tablaProductos tr").each(function () {
            let precio = parseFloat($(this).data("precio"));
            let cantidad = parseInt($(this).find(".cantidad-producto").val());
            if (isNaN(cantidad) || cantidad < 1) {
                cantidad = 1;
                $(this).find(".cantidad-producto").val(1);
            }
            let subtotalProducto = precio * cantidad;
            $(this).find(".precio-total-producto").text("S/ " + subtotalProducto.toFixed(2));
            subtotal += subtotalProducto;
        });

        let descuento = parseFloat($("#Descuento").val()) || 0;
        if (descuento < 0) {
            descuento = 0;
            $("#Descuento").val(0);
        }

        let totalFinal = subtotal - descuento;

        $("#subtotalReserva").text("S/ " + subtotal.toFixed(2));
        $("#descuentoReserva").text("- S/ " + descuento.toFixed(2));
        $("#totalReserva").text("S/ " + totalFinal.toFixed(2));
    }

    function cargarDatosIniciales() {
        try {
            const initialData = JSON.parse($("#initial-data").html());

            $.each(initialData.habitaciones, function (i, habitacion) {
                agregarFilaHabitacion(habitacion.idHabitacion, habitacion.infoHabitacion, habitacion.precioNocheGrabado);
            });

            $.each(initialData.productos, function (i, producto) {
                agregarFilaProducto(producto.idProducto, producto.nombreProducto, producto.cantidad, producto.precioUnitarioGrabado);
            });

            actualizarTotal();
        } catch (e) {
            console.error("No se pudieron cargar los datos iniciales.", e);
        }
    }

    // --- MANEJADOR DE ERRORES AJAX GLOBAL ---
    $(document).ajaxError(function (event, jqxhr, settings, thrownError) {
        if (jqxhr.status === 401 || (jqxhr.getResponseHeader("content-type") || "").toLowerCase().indexOf("text/html") > -1) {
            alert("Tu sesión ha expirado. Serás redirigido a la página de inicio de sesión.");
            window.location.href = "/Login";
        }
    });

    // --- LÓGICA DE EVENTOS ---

    // Búsquedas
    $("#btnBuscarCliente").on("click", function () {
        let termino = $("#busquedaCliente").val();
        $.ajax({
            url: urlBuscarClientes,
            data: { terminoBusqueda: termino },
            success: function (resultados) {
                let divResultados = $("#resultadosCliente");
                divResultados.empty();
                if (resultados.length > 0) {
                    $.each(resultados, function (i, cliente) {
                        let item = `<a href="#" class="list-group-item list-group-item-action btn-seleccionar-cliente" data-id="${cliente.idCliente}" data-nombre="${cliente.nombreCompleto}">
                                        ${cliente.nombreCompleto} (${cliente.numeroDocumento})
                                    </a>`;
                        divResultados.append(item);
                    });
                } else {
                    divResultados.append('<div class="list-group-item">No se encontraron clientes.</div>');
                }
            }
        });
    });

    $("#btnBuscarHabitacion").on("click", function () {
        let termino = $("#busquedaHabitacion").val();
        $.ajax({
            url: urlBuscarHabitaciones,
            data: { terminoBusqueda: termino },
            success: function (resultados) {
                let divResultados = $("#resultadosHabitacion");
                divResultados.empty();
                if (resultados.length > 0) {
                    $.each(resultados, function (i, habitacion) {
                        let yaAgregada = $(`#tablaHabitaciones tr[data-id="${habitacion.value}"]`).length > 0;
                        let item = `<div class="list-group-item ${yaAgregada ? 'list-group-item-secondary' : ''}">
                                        ${habitacion.text}
                                        <button type="button" class="btn btn-sm btn-success float-end btn-agregar-habitacion"
                                                data-id="${habitacion.value}" data-texto="${habitacion.text}" ${yaAgregada ? 'disabled' : ''}>
                                            ${yaAgregada ? 'Agregada' : 'Agregar'}
                                        </button>
                                    </div>`;
                        divResultados.append(item);
                    });
                } else {
                    divResultados.append('<div class="list-group-item">No se encontraron habitaciones.</div>');
                }
            }
        });
    });

    $("#btnBuscarProducto").on("click", function () {
        let termino = $("#busquedaProducto").val();
        $.ajax({
            url: urlBuscarProductos,
            data: { terminoBusqueda: termino },
            success: function (resultados) {
                let divResultados = $("#resultadosProducto");
                divResultados.empty();
                if (resultados.length > 0) {
                    $.each(resultados, function (i, producto) {
                        let item = `<div class="list-group-item">
                                        ${producto.text}
                                        <div class="float-end">
                                            <input type="number" value="1" min="1" class="form-control-sm d-inline-block me-2 cantidad-para-agregar" style="width: 60px;">
                                            <button type="button" class="btn btn-sm btn-success btn-agregar-producto" data-id="${producto.value}" data-texto="${producto.text}">Agregar</button>
                                        </div>
                                    </div>`;
                        divResultados.append(item);
                    });
                } else {
                    divResultados.append('<div class="list-group-item">No se encontraron productos.</div>');
                }
            }
        });
    });

    // Seleccionar y Agregar
    $("#resultadosCliente").on("click", ".btn-seleccionar-cliente", function (e) {
        e.preventDefault();
        $("#IdCliente").val($(this).data('id'));
        $("#infoCliente").removeClass("alert-secondary alert-danger").addClass("alert-info").html(`<strong>Cliente:</strong> ${$(this).data('nombre')}`);
        $("#resultadosCliente").empty();
    });

    $("#resultadosHabitacion").on("click", ".btn-agregar-habitacion", function () {
        let boton = $(this);
        let id = boton.data("id");
        let texto = boton.data("texto");
        let precio = parseFloat(texto.match(/S\/ (\d+\.\d+)/)[1]);

        boton.prop('disabled', true).text('Agregada');
        boton.closest('.list-group-item').addClass('list-group-item-secondary');

        agregarFilaHabitacion(id, texto, precio);
        actualizarTotal();
    });

    $("#resultadosProducto").on("click", ".btn-agregar-producto", function () {
        let id = $(this).data("id");
        let texto = $(this).data("texto");
        let cantidad = parseInt($(this).siblings(".cantidad-para-agregar").val());
        let precio = parseFloat(texto.match(/S\/ (\d+\.\d+)/)[1]);

        agregarFilaProducto(id, texto.split('(')[0].trim(), cantidad, precio);
        actualizarTotal();
    });

    // Actualizaciones en el resumen
    $("#FechaCheckIn, #FechaCheckOut, #Descuento").on("change input", actualizarTotal);

    $(".card-body").on("click", ".btn-eliminar-item", function () {
        let fila = $(this).closest("tr");
        let id = fila.data("id");
        let botonEnLista = $(`#resultadosHabitacion .btn-agregar-habitacion[data-id="${id}"]`);
        if (botonEnLista.length > 0) {
            botonEnLista.prop('disabled', false).text('Agregar');
            botonEnLista.closest('.list-group-item').removeClass('list-group-item-secondary');
        }
        fila.remove();
        actualizarTotal();
    });

    $("#tablaProductos").on("change input", ".cantidad-producto", function () {
        actualizarTotal();
    });


    // Envío del formulario principal
    $("#formEditarReserva").on("submit", function () {
        $("#hiddenInputsContainer").empty();
        $('#tablaHabitaciones tr').each(function () {
            let id = $(this).data('id');
            $('<input>').attr({ type: 'hidden', name: 'IdHabitaciones', value: id }).appendTo('#hiddenInputsContainer');
        });
        $('#tablaProductos tr').each(function (index) {
            let id = $(this).data('id');
            let cantidad = $(this).find('.cantidad-producto').val();
            $('<input>').attr({ type: 'hidden', name: `Productos[${index}].IdProducto`, value: id }).appendTo('#hiddenInputsContainer');
            $('<input>').attr({ type: 'hidden', name: `Productos[${index}].Cantidad`, value: cantidad }).appendTo('#hiddenInputsContainer');
        });
    });

    // --- INICIALIZACIÓN ---
    cargarDatosIniciales();
});
