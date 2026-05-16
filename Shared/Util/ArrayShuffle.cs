using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Util
{
    public static class ArrayShuffle
    {
        public static void Shuffle<T>(this T[] array)
        {
            var rnd = new Random();
            for (int i = 0; i < array.Length - 1; i++)
            {
                int v = rnd.Next(i, array.Length);
                T previousItem = array[i];
                T nextItem = array[v];
                array[v] = previousItem;
                array[i] = nextItem;
            }
        }
    }
}
