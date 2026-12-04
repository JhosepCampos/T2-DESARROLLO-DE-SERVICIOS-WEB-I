using T2CAMPOSCRUZJHOSEPANTONY.Models.Dtos;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Entities;

namespace T2CAMPOSCRUZJHOSEPANTONY.Services
{
    public interface IPasajeService
    {
        Task<List<PasajeEntity>> GetPasajes();
        Task<List<PasajeroEntity>> GetPasajeros();
        Task<PasajeEntity?> GetPasajePorId(int id_pasaje);
        Task<string> ActualizarPasaje(PasajeUpdateDto dto);
    }
}
