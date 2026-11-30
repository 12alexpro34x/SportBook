using System;
using System.Collections.Generic;
using System.Text;
using SportBook.Core.CustomEntities.Reporteria;

namespace SportBook.Core.Interfaces
{
    public interface IReportesRepository
    {
        Task<IEnumerable<ReporteReservasCancha>>
            GetReservasPorCanchaAsync(int limit = 10);
    }
}
