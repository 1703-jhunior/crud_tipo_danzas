using DbModel.demoDb;
using DtoModel.Danza;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.DanzaRepo.Contratos;
using Mvc.Repository.DanzaRepo.Mapping;

namespace Mvc.Repository.DanzaRepo.Implementacion
{
    public class DanzaRepository : IDanzaRepository
    {
        private readonly _demoContext _db;

        public DanzaRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<DanzaDto> Create(DanzaDto request)
        {
            Danza entity = DanzaMapping.ToEntity(request);
            await _db.Danza.AddAsync(entity);
            await _db.SaveChangesAsync();
            return DanzaMapping.ToDto(entity);
        }

        public async Task Delete(int id)
        {
            await _db.Danza.Where(x => x.Id == id).ExecuteDeleteAsync();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<List<DanzaDto>> GetAll()
        {
            List<Danza> data = await _db.Danza.ToListAsync();
            return DanzaMapping.ToDtoList(data);
        }

        public async Task<DanzaDto?> GetById(int id)
        {
            Danza? entity = await _db.Danza.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (entity == null) return null;
            return DanzaMapping.ToDto(entity);
        }

        public async Task<DanzaDto> Update(DanzaDto request)
        {
            var entity = await _db.Danza.FindAsync(request.Id);
            if (entity == null) throw new Exception("Danza no encontrada");

            entity.IdTipo = request.IdTipo;
            entity.Nombre = request.Nombre;
            entity.Origen = request.Origen;
            entity.Ritmo = request.Ritmo;
            entity.Vestimenta = request.Vestimenta;
            entity.Descripcion = request.Descripcion;
            entity.UserUpdate = request.UserUpdate;
            entity.DateUpdate = request.DateUpdate;

            await _db.SaveChangesAsync();
            return DanzaMapping.ToDto(entity);
        }
    }
}