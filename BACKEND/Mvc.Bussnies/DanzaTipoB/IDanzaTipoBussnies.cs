using DtoModel.Danza;

namespace Mvc.Bussnies.DanzaTipoB
{
    public interface IDanzaTipoBussnies
    {
        Task<List<DanzaTipoDto>> GetAll();
    }
}