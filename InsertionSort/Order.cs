using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsertionSort
{
    internal class Order
    {
        // Método estático que implementa el algoritmo de ordenamiento por inserción
        public static void InsertSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int actual = array[i]; // Valor a insertar
                int j = i - 1;


                // Se recorren los elementos mayores al valor actual
                while (j >= 0 && array[j] > actual)
                {
                    array[j + 1] = array[j];
                    j--;
                }


                // Se coloca el valor actual en su posición correcta
                array[j + 1] = actual;
            }
        }
    }
}
