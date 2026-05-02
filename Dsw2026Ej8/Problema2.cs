using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema2
    {
        public string CrearResumenVenta(long prdocutCode, string productDescription, int quantity, decimal unitPrice)
        {
            decimal total = quantity <= 0 ? 0 : quantity * unitPrice ;

            var resumen = new {
                CodProducto = prdocutCode,
                DescProducto = productDescription,
                Cantidad = quantity,
                PrecioUnitario = unitPrice,
                Total = total
            };

            return $"{resumen.CodProducto}-{resumen.DescProducto}-{resumen.Total}";

        }
    }
}
