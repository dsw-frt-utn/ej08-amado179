using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal partial class ProductHelper
    {
        private string FormatoMoneda(decimal price)
        {
            return price.ToString("C");
        }

    }
}
