using System;

namespace SortingApp
{
    public class QuickSort
    {
        public int[] Sort(int[] array)
        {
            if (array == null || array.Length <= 1)
                return array;

            return QuickSortInternal((int[])array.Clone(), 0, array.Length - 1);
        }

        private int[] QuickSortInternal(int[] array, int left, int right)
        {
            if (left >= right)
                return array;

            int pivotIndex = Partition(array, left, right);

            QuickSortInternal(array, left, pivotIndex - 1);
            QuickSortInternal(array, pivotIndex + 1, right);

            return array;
        }

        private int Partition(int[] array, int left, int right)
        {
            int pivot = array[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (array[j] <= pivot)
                {
                    i++;
                    Swap(ref array[i], ref array[j]);
                }
            }

            Swap(ref array[i + 1], ref array[right]);
            return i + 1;
        }

        private void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
    }
}