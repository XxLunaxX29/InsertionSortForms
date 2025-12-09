using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsertionSort
{
    internal class Order
    {
        public static void InsertSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int actual = array[i]; 
                int j = i - 1;

                while (j >= 0 && array[j] > actual)
                {
                    array[j + 1] = array[j];
                    array[j] = actual;
                    j--;
                }
                
                array[j + 1] = actual;
            }
        }
    }
}
