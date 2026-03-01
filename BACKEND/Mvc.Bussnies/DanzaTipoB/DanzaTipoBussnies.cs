using DtoModel.Danza;
using Mvc.Repository.DanzaTipoRepo.Contratos;

namespace Mvc.Bussnies.DanzaTipoB
{
    public class DanzaTipoBussnies : IDanzaTipoBussnies
    {
        private readonly IDanzaTipoRepository _repo;

        public DanzaTipoBussnies(IDanzaTipoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<DanzaTipoDto>> GetAll()
            => await _repo.GetAll();
    }
}