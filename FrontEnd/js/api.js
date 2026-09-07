/** @format */

// JavaScript source code
//conexion con la API
const API_BASE = "https://localhost:7239/api/v1"; // Reemplaza con la URL de tu API"
//EVENTOS -->EventController
//Ruta:[Route("api/v1/events")]]
export async function getEvents() {
  const response = await fetch(`${API_BASE}/events`);
  if (!response.ok) {
    throw new Error(`Error al obtener eventos: ${response.status}`);
  }
  return await response.json();
}
//SECTORES -->SectorController
//Ruta:[Route("api/v1/[controller]")]+[HttpGet("event/{eventId}")]
export async function getSectors(eventId) {
  const response = await fetch(`${API_BASE}/sectors/event/${eventId}`);
  if (!response.ok) {
    throw new Error(`Error al obtener sectores: ${response.status}`);
  }
  return await response.json();
}
//ASIENTOS -->SeatController
//Ruta:[Route("api/v1/[controller]")]+[HttpGet("available/{sectorId}")]
export async function getAvailableSeats(sectorId) {
  const response = await fetch(`${API_BASE}/seats/available/${sectorId}`);
  if (!response.ok) {
    throw new Error(
      `Error al obtener asientos disponibles: ${response.status}`,
    );
  }
  return await response.json();
}
//CONFIMAR RESERVA -->ReservationController
//Ruta:[Route("api/v1/[controller]")]+[HttpPost("reservationId/{reservationId}/confirm")]
//--> /api/v1 / Reservations / reservationId / { reservationId } / confirm ? userId = { userId }
export async function confirmReservation(reservationId, userId) {
  const response = await fetch(
    `${API_BASE}/reservations/reservationId/${reservationId}/confirm?userId=${userId}`,
    {
      method: "POST",
      headers: { "content-type": "application/json" },
    },
  );
  if (!response.ok) {
    throw new Error(`Error al confirmar reserva: ${response.status}`);
  }
  return await response.json();
}
//OBTENER RESERVA DE USUARIO -->ReservationController
//Ruta:[Route("api/v1/[controller]")]+[HttpGet("my/{userId}")]--> /api/v1 / Reservations / my / { userId }
export async function getUserReservations(userId) {
  const response = await fetch(`${API_BASE}/reservations/my/${userId}`);
  if (!response.ok) {
    throw new Error(
      `Error al obtener reservas del usuario: ${response.status}`,
    );
  }
  return await response.json();
}
