namespace C_Test.Study
{
    internal class SortingAlgorithm
    {
        public static void SelectedSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        (arr[i], arr[j]) = (arr[j], arr[i]);
                    }
                }
            }
        }
        public static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    }
                }
            }
        }

        public static int[] QuiakSort(int left, int right, int[] arr)
        {
            if (left < right)
            {
                int pivotIndex = left + ((right - left) / 2);
                int pivot = arr[pivotIndex];
                (arr[pivotIndex], arr[right]) = (arr[right], arr[pivotIndex]);
                int i = left;
                for (int j = left; j < right; j++)
                {
                    if (arr[j] < pivot)
                    {
                        (arr[i], arr[j]) = (arr[j], arr[i]);
                        i++;
                    }
                }
                (arr[i], arr[right]) = (arr[right], arr[i]);
                _ = QuiakSort(left, i - 1, arr);
                _ = QuiakSort(i + 1, right, arr);
            }
            return arr;
        }
    }
}
