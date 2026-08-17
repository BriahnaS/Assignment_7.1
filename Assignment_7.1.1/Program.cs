// Use a selection sorting algorithm to sort the test scores in ascending order

// Create array of integers for test scores 
int[] examScores = new int[] { 45, 90, 57, 82, 93, 77, 55, 85, 100, 93, 74 };

// Call Methods
Console.WriteLine($"Unsorted scores: ");
PrintArray(examScores);
Console.WriteLine();

SelectionSort(examScores); // Perform sort
Console.WriteLine($"Sorted scores:");
PrintArray(examScores);

// Create nested loops to point at the index and then go through array to find the smallest integer and move it to that index 
void SelectionSort(int[] array)
{
    for (int i = 0; i < array.Length; i++)
    {
        int indexOfNextLowest = i; // The next lowest should start at array[i] 
        for (int j = i + 1; j < array.Length; j++) // You only need to start at the next number since everything before array[i] should be sorted so j=i+1 & the inner loop won't run at i == array.Length -1 because it's immediately false
        {
            if (array[j] <= array[indexOfNextLowest])
            {
                indexOfNextLowest = j; // Keep track of where you need to move array[i] to
            }
        }
        (array[i], array[indexOfNextLowest]) = (array[indexOfNextLowest], array[i]); // Tuple to switch positions 
        // Console.WriteLine(array[i]); // Shouldn't put it in the for loop because it may not be completely sorted 
    }
}

void PrintArray(int[] array)
{
    foreach (int score in array)
    {
        Console.WriteLine(score);
    }
}