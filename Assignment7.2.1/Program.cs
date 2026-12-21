/*
7.2.1
Implement merge sort on an unsorted array of numbers. Take the array input from user.
*/


//int[] userArray = [9, 10, 15, -2, 5, 1]; //test case
int[] userArray = BuildArray();

Console.WriteLine($"Before\t{string.Join(", ",userArray)}");
MergeSort(userArray);
Console.WriteLine($"After\t{string.Join(", ",userArray)}");



int[] BuildArray()
{
    int arraySize = 0;
    while (arraySize <= 0)
    {
        Console.Write("Enter number of entries in array: ");
        if (!int.TryParse(Console.ReadLine(), out arraySize) || arraySize <= 0)
        {
            arraySize = 0;
        }
    }
    int[] userArray = new int[arraySize];
    for (int i = 0; i < userArray.Length; i++)
    {
        Console.Write($"Enter the {i} element: ");
        if (!int.TryParse(Console.ReadLine(), out int userEntry))
        {
            i--;
            continue;
        }
        else
        {
            userArray[i] = userEntry;
        }
    }
    return userArray;
}

void MergeSort(int[] nums)
{
    if (nums.Length <= 1) return;

    int middle = nums.Length / 2;
    int[] left = nums[..middle];
    int[] right = nums[middle..];
    MergeSort(left);
    MergeSort(right);
    Merge(left, right, nums);
}

void Merge(int[] left, int[] right, int[] destination)
{
    int leftIndex = 0;
    int rightIndex = 0;
    int destinationIndex = 0;
    while (leftIndex < left.Length && rightIndex < right.Length)
    {
        if (left[leftIndex] <= right[rightIndex])
        {
            destination[destinationIndex] = left[leftIndex];
            leftIndex++;
        }
        else
        {
            destination[destinationIndex] = right[rightIndex];
            rightIndex++;
        }
        destinationIndex++;
    }

    while (leftIndex < left.Length)
    {
        destination[destinationIndex] = left[leftIndex];
        leftIndex++;
        destinationIndex++;
    }

    while (rightIndex < right.Length)
    {
        destination[destinationIndex] = right[rightIndex];
        rightIndex++;
        destinationIndex++;
    }
}