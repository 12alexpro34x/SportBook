using System;
using System.Collections.Generic;
using System.Text;
using SportBook.Core.CustomEntities.Reporteria;
using SportBook.Core.Interfaces;
using SportBook.Services.Interfaces;

namespace SportBook.Services.Services
{
    public class ReportesService : IReportesService
    {
        public readonly IUnitOfWork _unitOfWork;

        public ReportesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ReporteReservasCancha>>
            GetReservasPorCanchaAsync(int limit = 10)
        {
            return await _unitOfWork.ReportesRepository
                .GetReservasPorCanchaAsync(limit);
        }
    }
}
