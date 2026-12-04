using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;
using System.Text.Json;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Dtos;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Entities;

namespace T2CAMPOSCRUZJHOSEPANTONY.Controllers
{
    public class PasajesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PasajesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        
        private HttpClient CrearClienteApi()
        {
            var client = _httpClientFactory.CreateClient();
            var baseUrl = $"{Request.Scheme}://{Request.Host}/api/PasajesApi/";
            client.BaseAddress = new Uri(baseUrl);
            return client;
        }
        
        [HttpGet]
        public async Task<IActionResult> ListadoPasajes(int pagina = 1)
        {
            if (pagina < 1) pagina = 1;
            int registrosPorPagina = 6;

            var client = CrearClienteApi();
            var response = await client.GetAsync("GetPasajes");

            var listaCompleta = new List<PasajeEntity>();
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                listaCompleta = JsonSerializer.Deserialize<List<PasajeEntity>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<PasajeEntity>();
            }

            int totalRegistros = listaCompleta.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            var itemsPaginados = listaCompleta
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            var modelo = new PaginacionDto<PasajeEntity>
            {
                Items = itemsPaginados,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };

            return View(modelo);
        }
        
        [HttpGet]
        public async Task<IActionResult> ActualizarPasaje(int id)
        {
            var client = CrearClienteApi();

            var resPasaje = await client.GetAsync($"GetPasajePorId/{id}");
            if (!resPasaje.IsSuccessStatusCode)
                return NotFound();

            var jsonPasaje = await resPasaje.Content.ReadAsStringAsync();
            var pasaje = JsonSerializer.Deserialize<PasajeEntity>(jsonPasaje, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (pasaje == null) return NotFound();

            await CargarPasajerosViewBag(client, pasaje.id_pasajero);

            var dto = new PasajeUpdateDto
            {
                id_pasaje = pasaje.id_pasaje,
                id_pasajero = pasaje.id_pasajero,
                id_vuelo = pasaje.id_vuelo,
                fecha_compra = pasaje.fecha_compra,
                precio_pagado = pasaje.precio_pagado,
                estado = pasaje.estado
            };

            return View(dto);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarPasaje(PasajeUpdateDto dto)
        {
            var client = CrearClienteApi();

            if (!ModelState.IsValid)
            {
                await CargarPasajerosViewBag(client, dto.id_pasajero);
                return View(dto);
            }

            var jsonContent = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await client.PutAsync("ActualizarPasaje", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                string mensajeApi = await response.Content.ReadAsStringAsync();
                TempData["Mensaje"] = mensajeApi.Trim('"');
                return RedirectToAction(nameof(ListadoPasajes));
            }

            ViewBag.Mensaje = "Error al actualizar el pasaje: " + await response.Content.ReadAsStringAsync();
            await CargarPasajerosViewBag(client, dto.id_pasajero);
            return View(dto);
        }

        private async Task CargarPasajerosViewBag(HttpClient client, int idPasajeroSeleccionado)
        {
            var resPasajeros = await client.GetAsync("GetPasajeros");
            var listaPasajeros = new List<PasajeroEntity>();

            if (resPasajeros.IsSuccessStatusCode)
            {
                var json = await resPasajeros.Content.ReadAsStringAsync();
                listaPasajeros = JsonSerializer.Deserialize<List<PasajeroEntity>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<PasajeroEntity>();
            }

            ViewBag.Pasajeros = new SelectList(listaPasajeros, "id_pasajero", "nompasajero", idPasajeroSeleccionado);
        }
    }
}
