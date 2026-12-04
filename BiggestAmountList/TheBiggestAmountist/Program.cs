using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

// This is the array that holds all the data from the input txt
string[] inventoryItems = new string[2021];
// Counts to put the item in the correct in the array
int counter = 0;
// Putting the current item in the array in memory, so it can check if its the same




String line;
try
{
    // Pass the file path and file name to the StreamReader constructor
    StreamReader sr = new StreamReader("C:\\Users\\Theodor\\Documents\\Coding\\c#\\BiggestAmountList\\TheBiggestAmountist\\input.txt");
    // Read the first line of text
    line = sr.ReadLine();
    // Continue to read until you reach end of file
    while (line != null)
    {
        // Write the line to console window
        inventoryItems[counter] = line;
        counter += 1;
        // REad the next line
        line = sr.ReadLine();
    }
    sr.Close();
}
catch(Exception e)
{
    Console.WriteLine("Exception: " + e.Message);
}
finally
{
    Console.WriteLine("Executing finally block.");
}



try
{
    createKeyValueList(inventoryItems);
}
catch(Exception Error)
{
    Console.WriteLine("Exception: " + Error.Message);
}



static void createKeyValueList(string[] array)
{
    Dictionary<string, int> numberAndHowTimes = new Dictionary<string, int>();
    Array.Sort(array);
    string currentItem = "";
    
   // string[] noDuplicates = array.Distinct().ToArray();

    // How would I put different numbers into a list, and count them all???
    for (int i = 0; i < array.Length; i++)
    {
        if (currentItem != array[i])
        {
            currentItem = array[i];
            
            numberAndHowTimes.Add(currentItem, 0);
        }
        else
        {
            numberAndHowTimes[currentItem] += 1;
        }
   }
    var sorted = numberAndHowTimes.OrderBy(number => number.Value);
   
    int biggestValue = 0;
    

    var firstNumber = sorted.First();
    var secondNumber = sorted.Skip(1).First();
    var thirdNumber = sorted.Skip(2).First();
    int[] finalValues = {Int32.Parse(firstNumber.Key), Int32.Parse(secondNumber.Key), Int32.Parse(thirdNumber.Key)};

    Console.WriteLine(finalValues[0] * finalValues[1] * finalValues[2]);
}
