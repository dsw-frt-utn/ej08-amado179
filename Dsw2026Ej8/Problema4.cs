using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            
            int suma = 0;
            int cantidadNotas = 0;

            //El HasValue se utiliza para verificar si la variable nullable tiene un valor asignado o no.
            //Si HasValue es true, entonces se puede acceder al valor a través de la propiedad Value.
            //Si HasValue es false, significa que la variable nullable no tiene un valor asignado y se considera como null.
            if (nota1.HasValue && nota1.Value >= 0 && nota1.Value <= 10)
            {
                 suma += nota1.Value;
                 cantidadNotas++;
            }

            if(nota2.HasValue && nota2.Value >= 0 && nota2.Value <= 10)
            {
                 suma += nota2.Value;
                 cantidadNotas++;
            }

            if(nota3.HasValue && nota3.Value >= 0 && nota3.Value <= 10)
            {
                 suma += nota3.Value;
                 cantidadNotas++;
            }

            if (cantidadNotas==0)
            {
                return 0;
            }
            else
            {
                return (double)suma / cantidadNotas;
                //Los parentesis alrededor de (double)suma son necesarios para el casting y convertir suma a un tipo de dato de punto flotante (double) antes de realizar la división. 
                //En este caso, es indiferente cual de los dos sea double
            }


        }


    }
}
