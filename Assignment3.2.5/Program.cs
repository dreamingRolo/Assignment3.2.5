/* Create a function that finds the index of a given item in the array
Examples
Search([1, 5, 3], 5) ➞ 1
Search([9, 8, 3], 3) ➞ 2
Search([1, 2, 3], 4) ➞ -1
Notes
If the item is not present, return -1.
*/

class Program
{
    public static int Search(int[] arr, int targetNumber)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == targetNumber)
            {
                return i;
            }
        }
        return -1;

    }

    static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of elements in the array: ");
        int sizeOfArray = Convert.ToInt32(Console.ReadLine());

        int[] numbers = new int[sizeOfArray];

        for (int i = 0; i < sizeOfArray; i++)
        {
            Console.Write($"Enter element {i}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Enter the number to search for: ");
        int targetNumber = Convert.ToInt32(Console.ReadLine());

        int index = Search(numbers, targetNumber);

        if (index != -1)
            Console.WriteLine($"The number {targetNumber} was found at index {index}.");
        else
            Console.WriteLine($"The number {targetNumber} was not found in the array.");


    }
}
