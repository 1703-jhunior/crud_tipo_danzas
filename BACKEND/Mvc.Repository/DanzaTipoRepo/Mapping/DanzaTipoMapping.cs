using DbModel.demoDb;
using DtoModel.Danza;

namespace Mvc.Repository.DanzaTipoRepo.Mapping
{
    public static class DanzaTipoMapping
    {
        public static DanzaTipoDto ToDto(this DanzaTipo tipo)
        {
            return new DanzaTipoDto
            {
                Id = tipo.Id,
                Codigo = tipo.Codigo,
                Descripcion = tipo.Descripcion,
                UserCreate = tipo.UserCreate,
                UserUpdate = tipo.UserUpdate,
                DateCreated = tipo.DateCreated,
                DateUpdate = tipo.DateUpdate
            };
        }

        public static DanzaTipo ToEntity(this DanzaTipoDto dto)
        {
            return new DanzaTipo
            {
                Id = dto.Id,
                Codigo = dto.Codigo,
                Descripcion = dto.Descripcion,
                UserCreate = dto.UserCreate,
                UserUpdate = dto.UserUpdate,
                DateCreated = dto.DateCreated,
                DateUpdate = dto.DateUpdate
            };
        }

        public static List<DanzaTipoDto> ToDtoList(this List<DanzaTipo> lista)
            => lista.Select(t => t.ToDto()).ToList();
    }
}