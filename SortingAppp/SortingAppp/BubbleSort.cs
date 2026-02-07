namespace SortingApp
{
    public class BubbleSort
    {
        public int[] Sort(int[] array)
        {
            if (array == null || array.Length <= 1)
                return array;

            int[] result = (int[])array.Clone();
            int n = result.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (result[j] > result[j + 1])
                    {
                        int temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }

            return result;
        }
    }
}