using System;
using System.Collections.Generic;
using System.Text;

namespace SportBook.Core.DTOs
{
    public class ReporteReservasCanchaDto
    {
        public long IdCancha { get; set; }

        public string NombreCancha { get; set; } = string.Empty;

        public long TotalReservas { get; set; }

        public long Confirmadas { get; set; }

        public long Canceladas { get; set; }
    }
}
