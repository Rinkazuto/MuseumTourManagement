using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Core.DataStructures
{
    //our own merge sort to put tours in time order
    public static class TourSorter
    {
        //based on Cormen et al. (2009) section 2.3.1, merge sort
        //O(k log k), keeps splitting in half then merges back up
        public static void MergeSort(Tour[] tours, int left, int right)
        {
            if (tours == null)
            {
                throw new ArgumentNullException(nameof(tours)); //no array to sort
            }
            if (left >= right)
            {
                return; //0 or 1 tour is already sorted
            }
            int middle = (left + right) / 2;
            MergeSort(tours, left, middle);
            MergeSort(tours, middle + 1, right);
            Merge(tours, left, middle, right);
        }

        //based on Cormen et al. (2009) section 2.3.1, the merge step
        //joins the two sorted halves back together
        private static void Merge(Tour[] tours, int left, int middle, int right)
        {
            Tour[] temp = new Tour[right - left + 1];
            int i = left;
            int j = middle + 1;
            int k = 0;
            //take whichever comes first from each half
            while (i <= middle && j <= right)
            {
                if (ComesBefore(tours[i], tours[j]))
                {
                    temp[k] = tours[i];
                    i++;
                }
                else
                {
                    temp[k] = tours[j];
                    j++;
                }
                k++;
            }
            //copy whatever is left over
            while (i <= middle)
            {
                temp[k] = tours[i];
                i++;
                k++;
            }
            while (j <= right)
            {
                temp[k] = tours[j];
                j++;
                k++;
            }
            //put the sorted part in the original array
            for (k = 0; k < temp.Length; k++)
            {
                tours[left + k] = temp[k];
            }
        }

        //earlier start time first, if same time then lower TourId first
        public static bool ComesBefore(Tour x, Tour y)
        {
            if (x.StartTime != y.StartTime)
            {
                return x.StartTime < y.StartTime;
            }
            return x.TourId <= y.TourId;
        }
        //trims the array down to just the tours that matched
        public static Tour[] CopyFirst(Tour[] array, int count)
        {
            if (count < 0 || count > array.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Count must be between 0 and the array length");
            }
            Tour[] result = new Tour[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = array[i];
            }
            return result;
        }
    }
}