namespace SportBook.Core.QueryFilters
{
    public class ReservaQueryFilter
    {
        public long? IdUsuario { get; set; }

        public long? IdCancha { get; set; }

        public long? IdEstado { get; set; }

        public DateOnly? Fecha { get; set; }
    }
}
