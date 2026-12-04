using T2CAMPOSCRUZJHOSEPANTONY.Models.Dtos;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Entities;

namespace T2CAMPOSCRUZJHOSEPANTONY.Repositories
{
    public interface IPasajeRepository
    {
        Task<List<PasajeEntity>> GetPasajes();
        Task<List<PasajeroEntity>> GetPasajeros();
        Task<PasajeEntity?> GetPasajePorId(int id_pasaje);
        Task<bool> ActualizarPasaje(PasajeUpdateDto dto);
    }
}
