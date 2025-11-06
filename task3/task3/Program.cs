using System;

//class Program
//
//    static void Main()
//    {
//        // Declare and initialize variables of different data types
//        byte byteVar = 10;
//        short shortVar = 200;
//        int intVar = 1000;
//        long longVar = 100000L;
//        float floatVar = 3.14f;
//        double doubleVar = 9.81;
//        decimal decimalVar = 19.99m;
//        char charVar = 'A';
//        bool boolVar = true;

//        // Type Conversion
//        string intToString = intVar.ToString();
//        string numberString = "3.14";
//        double stringToDouble = Convert.ToDouble(numberString);
//        // Print all variables with labels
//        Console.WriteLine("Data Types and Type Conversion Results:");
//        Console.WriteLine("---------------------------------------");
//        Console.WriteLine($"byte value: {byteVar}");
//        Console.WriteLine($"short value: {shortVar}");
//        Console.WriteLine($"int value: {intVar}");
//        Console.WriteLine($"long value: {longVar}");
//        Console.WriteLine($"float value: {floatVar}");
//        Console.WriteLine($"double value: {doubleVar}");
//        Console.WriteLine($"decimal value: {decimalVar}");
//        Console.WriteLine($"char value: {charVar}");
//        Console.WriteLine($"bool value: {boolVar}");
//        Console.WriteLine();
//        Console.WriteLine($"Integer (42) converted to string: {intToString}");
//        Console.WriteLine($"String (\"3.14\") converted to double: {stringToDouble}");
//    }
//}

//class Sample
//{
//    static void Main()
//    {
//        // Create a single-dimensional integer array
//        int[] favoriteNumbers = { 25, 7, 42, 18, 99 };

//        Console.WriteLine("Original Array:");
//        for (int i = 0; i < favoriteNumbers.Length; i++)
//        {
//            Console.Write(favoriteNumbers[i] + " ");
//        }
//        Console.WriteLine("\n");

//        // Sort the array in ascending order
//        Array.Sort(favoriteNumbers);
//        Console.WriteLine("Array after sorting (ascending):");
//        for (int i = 0; i < favoriteNumbers.Length; i++)
//        {
//            Console.Write(favoriteNumbers[i] + " ");
//        }
//        Console.WriteLine("\n");

//        // Reverse the array (to get descending order)
//        Array.Reverse(favoriteNumbers);
//        Console.WriteLine("Array after reversing (descending):");
//        for (int i = 0; i < favoriteNumbers.Length; i++)
//        {
//            Console.Write(favoriteNumbers[i] + " ");
//        }
//        Console.WriteLine("\n");

//        // Find the index of a specific number
//        int searchNumber = 42;
//        int position = Array.IndexOf(favoriteNumbers, searchNumber);

//        // Display the result
//        if (position >= 0)
//        {
//            Console.WriteLine($"The number {searchNumber} is found at index position: {position}");
//        }
//        else
//        {
//            Console.WriteLine($"The number {searchNumber} is not found in the array.");
//        }
//    }
//}


//class BirthdayReminder
//{
//    static void Main()
//    {
//        // Create a DateTime object for a specific birthday
//        DateTime birthdate = new DateTime(2003, 4, 22); // April 22, 2003

//        // Get the current date and time
//        DateTime currentDateTime = DateTime.Now;

//        // Calculate age using TimeSpan
//        TimeSpan ageSpan = currentDateTime - birthdate;
//        int ageInYears = (int)(ageSpan.Days / 365); // Account for leap years

//        // Print birthdate, current date, and age
//        Console.WriteLine($"Birthdate: {birthdate:D}");
//        Console.WriteLine($"Current Date and Time: {currentDateTime:F}");
//        Console.WriteLine($"Age: {ageInYears} years");
//        Console.WriteLine();

//        // Add 10 days to birthdate and print the resulting date
//        DateTime birthdatePlus10Days = birthdate.AddDays(10);
//        Console.WriteLine($"Birthdate + 10 days: {birthdatePlus10Days:D}");
//    }
//}

class Collection
{
    static void Main()
    {
        // Create a List<string> with 3 favorite fruits
        List<string> favoriteFruits = new List<string> { "Apple", "Mango", "Banana" };

        Console.WriteLine("Initial Fruits List:");
        foreach (string fruit in favoriteFruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine();

        // Add a new fruit to the list
        favoriteFruits.Add("Orange");
        Console.WriteLine("After adding Orange:");
        foreach (string fruit in favoriteFruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine();

        // Remove one fruit from the list
        favoriteFruits.Remove("Banana");
        Console.WriteLine("After removing Banana:");
        foreach (string fruit in favoriteFruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine();

        // Create a Dictionary<int, string> with fruit IDs and names
        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Mango" },
            { 3, "Orange" }
        };

        Console.WriteLine("Initial Fruit Dictionary:");
        foreach (KeyValuePair<int, string> entry in fruitDictionary)
        {
            Console.WriteLine($"ID: {entry.Key}, Fruit: {entry.Value}");
        }
        Console.WriteLine();

        // Add a new entry to the dictionary
        fruitDictionary.Add(4, "Strawberry");
        Console.WriteLine("After adding Strawberry:");
        foreach (KeyValuePair<int, string> entry in fruitDictionary)
        {
            Console.WriteLine($"ID: {entry.Key}, Fruit: {entry.Value}");
        }
    }
}