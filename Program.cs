using System; 

class Assignment4_3_3
{
    static void Main()
    {
        Console.Write("Input the number of elements to be stored in the Array: ");
        int i = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[i];

        Console.WriteLine("input {0} elements in the array: ", i);
        for (int j = 0; j < i; j++)
        {
            Console.WriteLine("element - {0} : ", j);
            arr[j] = Convert.ToInt32 (Console.ReadLine());
        }


        Console.WriteLine("The unique elements found in the array are: ");

        for (int j = 0; j < i; j++)
        {
            bool Unique = true;

            for (int n = 0; n < i; n++)
            {
                if (j != n && arr[j] == arr[n])
                {
                    Unique = false;
                    break;
                }
            }

            if(Unique)
            {
                Console.Write(arr[j] + " ");


            }
        }

        Console.WriteLine();
    }
}