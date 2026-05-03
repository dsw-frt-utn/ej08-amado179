using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class WholesaleSale : Sale
    {
        public WholesaleSale(decimal monto) : base(monto)
        {
        }
        public override decimal CalculateTotal()
        {// Se retorna el importe con un descuento del 10%
            
            return monto * 0.9m;

        }

    }
}
