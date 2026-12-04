using T2CAMPOSCRUZJHOSEPANTONY.Models.Dtos;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Entities;
using T2CAMPOSCRUZJHOSEPANTONY.Repositories;

namespace T2CAMPOSCRUZJHOSEPANTONY.Services
{
    public class PasajeService : IPasajeService
    {
        private readonly IPasajeRepository _pasajeRepository;

        public PasajeService(IPasajeRepository pasajeRepository)
        {
            _pasajeRepository = pasajeRepository;
        }

        public async Task<List<PasajeEntity>> GetPasajes()
        {
            return await _pasajeRepository.GetPasajes();
        }

        public async Task<List<PasajeroEntity>> GetPasajeros()
        {
            return await _pasajeRepository.GetPasajeros();
        }

        public async Task<PasajeEntity?> GetPasajePorId(int id_pasaje)
        {
            if (id_pasaje <= 0) return null;
            return await _pasajeRepository.GetPasajePorId(id_pasaje);
        }

        public async Task<string> ActualizarPasaje(PasajeUpdateDto dto)
        {
            if (dto.id_pasaje <= 0)
                throw new Exception("El ID del pasaje no es válido.");

            if (dto.precio_pagado <= 0)
                throw new Exception("El precio pagado debe ser mayor a cero.");

            bool actualizado = await _pasajeRepository.ActualizarPasaje(dto);

            if (!actualizado)
                throw new Exception($"No se encontró el pasaje con ID {dto.id_pasaje} para actualizar.");

            return "Pasaje actualizado correctamente.";
        }
    }
}
