using DbModel.demoDb;
using DtoModel.Danza;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.DanzaTipoRepo.Contratos;
using Mvc.Repository.DanzaTipoRepo.Mapping;

namespace Mvc.Repository.DanzaTipoRepo.Implementacion
{
    public class DanzaTipoRepository : IDanzaTipoRepository
    {
        private readonly _demoContext _db;

        public DanzaTipoRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<List<DanzaTipoDto>> GetAll()
        {
            List<DanzaTipo> data = await _db.DanzaTipo.ToListAsync();
            return DanzaTipoMapping.ToDtoList(data);
        }

        public Task<DanzaTipoDto> Create(DanzaTipoDto request) => throw new NotImplementedException();
        public Task Delete(int id) => throw new NotImplementedException();
        public Task<DanzaTipoDto?> GetById(int id) => throw new NotImplementedException();
        public Task<DanzaTipoDto> Update(DanzaTipoDto request) => throw new NotImplementedException();

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}