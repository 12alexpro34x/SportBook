using SportBook.Core.CustomEntities.Reporteria;

namespace SportBook.Services.Interfaces
{
    public interface IReportesService
    {
        Task<IEnumerable<ReporteReservasCancha>>
            GetReservasPorCanchaAsync(int limit = 10);
    }
}