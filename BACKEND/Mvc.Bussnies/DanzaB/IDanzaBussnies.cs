using DtoModel.Danza;

namespace Mvc.Bussnies.DanzaB
{
    public interface IDanzaBussnies
    {
        Task<List<DanzaDto>> GetAll();
        Task<DanzaDto?> GetById(int id);
        Task<DanzaDto> Create(DanzaDto request);
        Task<DanzaDto?> Update(DanzaDto request);
        Task Delete(int id);
    }
}