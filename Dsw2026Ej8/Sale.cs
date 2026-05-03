using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Sale
    {
        public decimal monto { get; set; }

        public Sale(decimal monto)
        {
            this.monto = monto;
        }

        public virtual decimal CalculateTotal()
        {
            return monto;
        }

    }
}
