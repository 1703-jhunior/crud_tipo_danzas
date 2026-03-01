using DtoModel.Danza;
using Mvc.Repository.General.Contratos;

namespace Mvc.Repository.DanzaTipoRepo.Contratos
{
    public interface IDanzaTipoRepository : ICrudRepository<DanzaTipoDto>, IDisposable
    {
    }
}