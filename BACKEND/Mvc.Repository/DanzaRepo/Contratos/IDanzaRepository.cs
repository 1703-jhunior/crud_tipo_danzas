using DtoModel.Danza;
using Mvc.Repository.General.Contratos;

namespace Mvc.Repository.DanzaRepo.Contratos
{
    public interface IDanzaRepository : ICrudRepository<DanzaDto>, IDisposable
    {
    }
}