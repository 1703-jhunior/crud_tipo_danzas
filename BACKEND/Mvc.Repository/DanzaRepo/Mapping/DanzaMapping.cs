using DbModel.demoDb;
using DtoModel.Danza;

namespace Mvc.Repository.DanzaRepo.Mapping
{
    public static class DanzaMapping
    {
        public static DanzaDto ToDto(this Danza danza)
        {
            return new DanzaDto
            {
                Id = danza.Id,
                IdTipo = danza.IdTipo,
                Nombre = danza.Nombre,
                Origen = danza.Origen,
                Ritmo = danza.Ritmo,
                Vestimenta = danza.Vestimenta,
                Descripcion = danza.Descripcion,
                UserCreate = danza.UserCreate,
                UserUpdate = danza.UserUpdate,
                DateCreated = danza.DateCreated,
                DateUpdate = danza.DateUpdate
            };
        }

        public static Danza ToEntity(this DanzaDto dto)
        {
            return new Danza
            {
                Id = dto.Id,
                IdTipo = dto.IdTipo,
                Nombre = dto.Nombre,
                Origen = dto.Origen,
                Ritmo = dto.Ritmo,
                Vestimenta = dto.Vestimenta,
                Descripcion = dto.Descripcion,
                UserCreate = dto.UserCreate,
                UserUpdate = dto.UserUpdate,
                DateCreated = dto.DateCreated,
                DateUpdate = dto.DateUpdate
            };
        }

        public static List<DanzaDto> ToDtoList(this List<Danza> lista)
            => lista.Select(d => d.ToDto()).ToList();

        public static List<Danza> ToEntityList(this List<DanzaDto> lista)
            => lista.Select(d => d.ToEntity()).ToList();
    }
}