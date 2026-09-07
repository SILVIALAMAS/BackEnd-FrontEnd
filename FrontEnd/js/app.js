/** @format */

// JavaScript source code
import {
  getEvents,
  getSectors,
  getAvailableSeats,
  confirmReservation,
  getUserReservations,
} from "./api.js";
//VARIABLES GLOBALES
let eventoActual = null;
let sectorActual = null;
let asientosSeleccionados = [];
let tiempoRestante = 300; // 5 minutos en segundos
let temporizador = null;
const userId = 1; // Simulación de un usuario logueado con ID 1

//AL CARGAR LA PAGINA
document.addEventListener("DOMContentLoaded", () => {
  document
    .getElementById("btn-volver-eventos")
    .addEventListener("click", volverAEventos);
  document
    .getElementById("btn-volver-sectores")
    .addEventListener("click", volverASectores);
  document
    .getElementById("btn-confirmar-reserva")
    .addEventListener("click", confirmarReservaHandler);
  document
    .getElementById("btn-cancelar-reserva")
    .addEventListener("click", cancelarReserva);
  cargarEventos();
});

//CARGAR TODOS LOS EVENTOS
async function cargarEventos() {
  try {
    const eventos = await getEvents();
    const contenedor = document.getElementById("lista-eventos");

    contenedor.innerHTML = eventos
      .map(
        (e) => `
            <div class="tarjeta-evento" data-id="` + e.id + `">
              <h3>` + e.name + `</h3>
              <p class="descripcion">` + (e.description || "") + `</p>
              <p><strong>Fecha:</strong> ` + new Date(e.eventDate).toLocaleDateString() + `</p>
              <p><strong>Ubicación:</strong> ` + e.venue + `</p>
              <button class="btn elegir" data-evento-id="` + e.id + `">Elegir y Ver Sectores</button>
            </div>
          `,
      )
      .join(""); // Renderizar los eventos en el contenedor
    //Asignar click a cada boton de evento
    contenedor.querySelectorAll(".btn.elegir").forEach((boton) => {
      boton.addEventListener("click", (e) => {
        const eventoId = e.target.dataset.eventoId;
        elegirEvento(eventoId);
      });
    });
  } catch (error) {
    document.getElementById("lista-eventos").innerHTML =
      "<p class=\"error\">Error al cargar eventos: " + error.message + "</p>";
    //Verifica que el backend este corriendo y que la ruta sea correcta
  }
}

//SELECCIONAR / DESELECCIONAR ASIENTOS
function toggleSeatSelection(elemento) {
  elemento.classList.toggle("seleccionado");
  const seatId = elemento.dataset.seatId;
  if (elemento.classList.contains("seleccionado")) {
    asientosSeleccionados.push(seatId);
  } else {
    asientosSeleccionados = asientosSeleccionados.filter((id) => id !== seatId);
  }
  //habilitar/deshabilitar boton de confirmar reserva
  document.getElementById("btn-confirmar-reserva").disabled =
    asientosSeleccionados.length === 0;
}

//CONFIRMAR RESERVA --LA RUTA /api/v1/reservations/reservationId/{id}/confirm
async function confirmarReservaHandler() {
  if (asientosSeleccionados.length === 0) {
    alert("⚠️ Seleccioná al menos un asiento");
    return;
  }

  if (
    !confirm(
      "¿Confirmar reserva de " + asientosSeleccionados.length + " asiento(s)?",
    )
  )
    return;

  // ⏹️ Detener contador
  detenerContador();

  try {
    // ⚠️ Tu ruta necesita: reservationId (del evento) + userId como query param
    const resultado = await confirmarReserva(eventoActual, userId);

    if (resultado.success || resultado.id) {
      alert("✅ ¡Reserva confirmada! 🎉");
      volverAEventos();
      cargarEventos(); // ⚡ Refrescar lista
    } else {
      alert("❌ " + (resultado.message || "No se pudo reservar"));
    }
  } catch (error) {
    alert("❌ Error: " + error.message);
  }
}

// ==============================================
// ❌ CANCELAR RESERVA
// ==============================================
function cancelarReserva() {
  if (confirm("¿Cancelar? Se perderá la selección y el tiempo.")) {
    detenerContador();
    volverAEventos();
  }
}

// ==============================================
// ⏱️ CONTADOR DE 5 MINUTOS
// ==============================================
function iniciarContador() {
  tiempoRestante = 5 * 60; // Reiniciar a 5 minutos
  clearInterval(temporizador);

  // Mostrar el contador
  document.getElementById("contador-tiempo").classList.remove("oculto");
  document.getElementById("contador-tiempo").classList.remove("urgente");

  // Actualizar cada segundo
  temporizador = setInterval(() => {
    tiempoRestante--;

    const min = Math.floor(tiempoRestante / 60)
      .toString()
      .padStart(2, "0");
    const seg = (tiempoRestante % 60).toString().padStart(2, "0");

    document.getElementById("minutos").textContent = min;
    document.getElementById("segundos").textContent = seg;

    // ⚠️ Cuando falten menos de 1 minuto → se pone ROJO
    if (tiempoRestante <= 60) {
      document.getElementById("contador-tiempo").classList.add("urgente");
    }

    // ❌ SE VENCIÓ EL TIEMPO
    if (tiempoRestante <= 0) {
      clearInterval(temporizador);
      alert("⏰ ¡Se venció el tiempo! La reserva se canceló.");
      cancelarReserva();
    }
  }, 1000);
}

// ==============================================
// ⏹️ DETENER CONTADOR
// ==============================================
function detenerContador() {
  clearInterval(temporizador);
  document.getElementById("contador-tiempo").classList.add("oculto");
  document.getElementById("contador-tiempo").classList.remove("urgente");
}

// ==============================================
// 🔄 NAVEGACIÓN: Volver entre pasos
// ==============================================
function volverAEventos() {
  detenerContador();
  eventoActual = null;
  sectorActual = null;
  asientosSeleccionados = [];
  mostrarSeccion("eventos");
}

function volverASectores() {
  detenerContador();
  sectorActual = null;
  asientosSeleccionados = [];
  mostrarSeccion("sectores");
}

// ==============================================
// 👁️ MOSTRAR/OCULTAR SECCIONES
// ==============================================
function mostrarSeccion(nombre) {
  document.getElementById("seccion-eventos").classList.add("oculto");
  document.getElementById("seccion-sectores").classList.add("oculto");
  document.getElementById("seccion-asientos").classList.add("oculto");

  switch (nombre) {
    case "eventos":
      document.getElementById("seccion-eventos").classList.remove("oculto");
      break;
    case "sectores":
      document.getElementById("seccion-sectores").classList.remove("oculto");
      break;
    case "asientos":
      document.getElementById("seccion-asientos").classList.remove("oculto");
      break;
  }
}

async function elegirEvento(eventoId) {
  eventoActual = eventoId;
  try {
    const sectores = await getSectors(eventoId);
    const contenedor = document.getElementById("lista-sectores");
    contenedor.innerHTML = sectores.map((sector) =>
      "<button class=\"btn elegir-sector\" data-sector-id=\"" + sector.id + "\">" +
      sector.name + "</button>"
    ).join("");
    contenedor.querySelectorAll(".elegir-sector").forEach((boton) => {
      boton.addEventListener("click", () => elegirSector(boton.dataset.sectorId));
    });
    mostrarSeccion("sectores");
  } catch (error) {
    document.getElementById("lista-sectores").innerHTML =
      "<p class=\"error\">Error al cargar sectores: " + error.message + "</p>";
  }
}

async function elegirSector(sectorId) {
  sectorActual = sectorId;
  try {
    const asientos = await getAvailableSeats(sectorId);
    const contenedor = document.getElementById("grilla-asientos");
    contenedor.innerHTML = asientos.map((asiento) =>
      "<button class=\"asiento\" data-seat-id=\"" + asiento.id + "\">" +
      asiento.rowIdentifier + asiento.seatNumber + "</button>"
    ).join("");
    contenedor.querySelectorAll(".asiento").forEach((asiento) => {
      asiento.addEventListener("click", () => toggleSeatSelection(asiento));
    });
    document.getElementById("btn-confirmar-reserva").disabled = true;
    iniciarContador();
    mostrarSeccion("asientos");
  } catch (error) {
    document.getElementById("grilla-asientos").innerHTML =
      "<p class=\"error\">Error al cargar asientos: " + error.message + "</p>";
  }
}
