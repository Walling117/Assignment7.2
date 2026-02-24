namespace Assignment7._2
{
    internal class Program
    {
        public static void Merge(int[] array, int left, int mid, int right)
        {
            int[] tempArray = new int[right - left + 1];
            int k = 0;
            int i = left;
            int j = mid + 1;

            while(i <= mid && j <= right)
            {
                if (array[i] <= array[j])
                {
                    tempArray[k] = array[i];
                    i++;
                }
                else
                {
                    tempArray[k] = array[j];
                    j++;
                }
                k++;
            }

            while(i <= mid)
            {
                tempArray[k] = array[i];
                i++;
                k++;
            }
            while(j <= right)
            {
                tempArray[k] = array[j];
                j++;
                k++;
            }

            for(int x = 0; x < tempArray.Length; x++)
            {
                array[left + x] = tempArray[x];
            }
        }

        public static void Divide(int left, int right, int[] array)
        {
            if(left < right)
            {
                int mid = (left + right) / 2;
                Divide(left, mid, array);
                Divide(mid+1, right, array);
                Merge(array, left, mid, right);
            }
        }

        public static string SwapVowels(string s)
        {
            string vowels = "aeiouAEIOU";
            char[] chars = s.ToCharArray();
            int left = 0;
            int right = chars.Length-1;

            while(left < right)
            {
                while (!vowels.Contains(chars[left]) && left < right)
                    left++;
                while (!vowels.Contains(chars[right]) && right > left)
                    right--;

                if(left < right)
                {
                char temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;
                left++;
                right--;
                }
            }
            return new string(chars);
        }

        public static bool IsAnagram(string s1, string s2)
        {
            if (s1.Length != s2.Length)
                return false;
            Dictionary<char, int> dictionary = new Dictionary<char, int>();
            for (int i = 0; i < s1.Length; i++)
            {
                if (dictionary.ContainsKey(s1[i]))
                    dictionary[s1[i]]++;
                else
                    dictionary.Add(s1[i], 1);
            }

            for (int i = 0; i < s2.Length; i++)
            {
                if (!dictionary.ContainsKey(s2[i]))                                 
                    return false;
                dictionary[s2[i]]--;

                if (dictionary[s2[i]] < 0)
                    return false;
                

            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.Write("Input: intelligent\nOutput: ");
            Console.Write(SwapVowels("intelligent"));

            Console.Write("\n\n\nInput: anagram, nagaram\nOutput: ");
            Console.WriteLine((IsAnagram("anagram","nagaram")));


            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Please enter the size of your array");

            int size;
            while (!int.TryParse(Console.ReadLine(), out size)) ;
            int[] arr = new int[size];
            
            for(int i = 0; i < size; i++)
            {
                Console.Write($"Please enter value for element {i+1}: ");
                while(!int.TryParse(Console.ReadLine(), out arr[i]));
            }
            Divide(0, arr.Length - 1, arr);
            Array.ForEach(arr, (i) =>
            {
                Console.Write(i + " ");
            });
        }
    }
}
