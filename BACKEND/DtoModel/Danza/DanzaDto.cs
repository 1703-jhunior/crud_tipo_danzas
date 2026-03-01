namespace DtoModel.Danza
{
    public class DanzaDto
    {
        public int Id { get; set; }
        public int IdTipo { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Origen { get; set; }
        public string? Ritmo { get; set; }
        public string? Vestimenta { get; set; }
        public string? Descripcion { get; set; }
        public int UserCreate { get; set; }
        public int? UserUpdate { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}