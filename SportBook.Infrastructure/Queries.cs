using System;
using System.Collections.Generic;
using System.Text;

namespace SportBook.Infrastructure.Queries.Reportes
{
    public static class Reportes
    {
        public static string ReservasPorCanchaMySql = @"
            SELECT
                c.id_cancha AS IdCancha,
                c.nombre AS NombreCancha,
                COUNT(r.id_reserva) AS TotalReservas,

                COALESCE(SUM(
                    CASE
                        WHEN UPPER(e.nombre) = 'CONFIRMADA'
                        THEN 1 ELSE 0
                    END
                ), 0) AS Confirmadas,

                COALESCE(SUM(
                    CASE
                        WHEN UPPER(e.nombre) = 'CANCELADA'
                        THEN 1 ELSE 0
                    END
                ), 0) AS Canceladas

            FROM cancha c

            LEFT JOIN reserva r
                ON r.id_cancha = c.id_cancha

            LEFT JOIN estado_reserva e
                ON e.id_estado = r.id_estado

            GROUP BY
                c.id_cancha,
                c.nombre

            ORDER BY TotalReservas DESC, c.id_cancha

            LIMIT @Limit;
        ";
    }
}
