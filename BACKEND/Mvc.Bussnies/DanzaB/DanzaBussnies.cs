using DtoModel.Danza;
using Mvc.Repository.DanzaRepo.Contratos;

namespace Mvc.Bussnies.DanzaB
{
    public class DanzaBussnies : IDanzaBussnies
    {
        private readonly IDanzaRepository _repo;

        public DanzaBussnies(IDanzaRepository repo)
        {
            _repo = repo;
        }

        public async Task<DanzaDto> Create(DanzaDto request)
            => await _repo.Create(request);

        public async Task Delete(int id)
            => await _repo.Delete(id);

        public async Task<List<DanzaDto>> GetAll()
            => await _repo.GetAll();

        public async Task<DanzaDto?> GetById(int id)
            => await _repo.GetById(id);

        public async Task<DanzaDto?> Update(DanzaDto request)
        {
            DanzaDto? existe = await _repo.GetById(request.Id);
            if (existe == null) throw new Exception("Danza a actualizar no existe");
            return await _repo.Update(request);
        }
    }
}