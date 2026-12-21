/*
7.1.1
1. You are a student who has recently taken an exam with your classmates. 
However, the professor has not yet provided the students with a sorted list of exam scores. 
To make things easier, you write a program to sort exam scores in ascending order using the selection sort algorithm. 
This way, you can obtain the sorted list of scores and see how you performed compared to your classmates. 
Also, you choose selection sort since that is an easy way of implementation.
*/

int[] scores = [20, 100, 34, 54, 95, 22, 20];
Console.WriteLine($"Before\t{string.Join(", ",scores)}");

SelectionSort(scores);
Console.WriteLine($"After\t{string.Join(", ",scores)}");




void SelectionSort(int[] arrayToSort)
{

    for (int i = 0; i < arrayToSort.Length - 1; i++) 
    {
        int minIndex = i;
        for (int j = i + 1; j < arrayToSort.Length; j++) 
        {
            if (arrayToSort[j] < arrayToSort[minIndex]) 
            {
                minIndex = j;
            }
        }
        if (minIndex != i)
        {
            (arrayToSort[i], arrayToSort[minIndex]) = (arrayToSort[minIndex], arrayToSort[i]);
        }

    }
    return;
}