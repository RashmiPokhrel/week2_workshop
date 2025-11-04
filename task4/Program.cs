// See https://aka.ms/new-console-template for more information
int[] array = { 1, 2, 3, 4, 5 };

//Array.Sort()
Array.Sort(array);
Console.WriteLine("Sorted array are:" + array);

//Array.Reverse()
Array.Reverse(array);
Console.WriteLine("Reversed array are:" + array);

//Using a for loop to print each element of the array
for (int i = 0; i < array.Length; i++)
{
    Console.WriteLine(array[i]);
}

//Array.IndexOf() to find the position of specific element
int index = Array.IndexOf(array, 3);
Console.WriteLine("Index of 3 is: " + index);
