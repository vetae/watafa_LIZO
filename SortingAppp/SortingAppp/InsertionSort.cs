namespace SortingApp
{
    public class InsertionSort
    {
        public int[] Sort(int[] array)
        {
            if (array == null || array.Length <= 1)
                return array;

            int[] result = (int[])array.Clone();

            for (int i = 1; i < result.Length; i++)
            {
                int key = result[i];
                int j = i - 1;

                while (j >= 0 && result[j] > key)
                {
                    result[j + 1] = result[j];
                    j--;
                }
                result[j + 1] = key;
            }

            return result;
        }
    }
}