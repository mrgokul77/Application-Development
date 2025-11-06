using System;
using System.Collections.Generic;

namespace Workshop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1_VariablesAndInterpolation();
            Task2_CircleConstants();
            Task3_DataTypesAndConversion();
            Task4_ArrayMethods();
            Task5_DateTimeAndAge();
            Task6_ListAndDictionary();
        }

        static void Task1_VariablesAndInterpolation()
        {
            string userName = "Gokul";
            int luckyNumber = 7;
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");
            Console.WriteLine();
        }

        static void Task2_CircleConstants()
        {
            const double PI = 3.14;
            double radius = 5;
            double area = PI * radius * radius;
            double perimeter = 2 * PI * radius;
            Console.WriteLine($"Area: {area}");
            Console.WriteLine($"Perimeter: {perimeter}");
            Console.WriteLine();
        }

        static void Task3_DataTypesAndConversion()
        {
            byte byteValue = 255;
            short shortValue = -32768;
            int intValue = 42;
            long longValue = 9558432155L;
            float floatValue = 3.14F;
            double doubleValue = 9.81;
            decimal decimalValue = 19.99M;
            char charValue = 'A';
            bool boolValue = true;

            string stringFromInt = intValue.ToString();
            double convertedDouble = Convert.ToDouble("3.14");

            Console.WriteLine($"byte: {byteValue}");
            Console.WriteLine($"short: {shortValue}");
            Console.WriteLine($"int: {intValue}");
            Console.WriteLine($"long: {longValue}");
            Console.WriteLine($"float: {floatValue}");
            Console.WriteLine($"double: {doubleValue}");
            Console.WriteLine($"decimal: {decimalValue}");
            Console.WriteLine($"char: {charValue}");
            Console.WriteLine($"bool: {boolValue}");
            Console.WriteLine($"Integer 42 converted to string: \"{stringFromInt}\"");
            Console.WriteLine($"String \"3.14\" converted to double: {convertedDouble}");
            Console.WriteLine();
        }

        static void Task4_ArrayMethods()
        {
            int[] favoriteNumbers = { 7, 77, 8, 17, 69 };

            Console.WriteLine("Original Array:");
            PrintArray(favoriteNumbers);

            Array.Sort(favoriteNumbers);
            Console.WriteLine("\nSorted Array (Ascending):");
            PrintArray(favoriteNumbers);

            Array.Reverse(favoriteNumbers);
            Console.WriteLine("\nReversed Array (Descending):");
            PrintArray(favoriteNumbers);

            int searchNumber = 8;
            int index = Array.IndexOf(favoriteNumbers, searchNumber);
            Console.WriteLine($"\nNumber {searchNumber} is at index: {index}");
            Console.WriteLine();
        }

        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }

        static void Task5_DateTimeAndAge()
        {
            DateTime birthDate = new DateTime(2006, 3, 31);
            DateTime today = DateTime.Today;

            if (birthDate > today)
            {
                Console.WriteLine("Error: Birthdate is in the future. Please correct it.");
                Console.WriteLine();
                return;
            }

            TimeSpan ageSpan = today - birthDate;
            int years = (int)(ageSpan.Days / 365.25);
            int months = (int)((ageSpan.Days % 365.25) / 30.44);
            int days = (int)((ageSpan.Days % 365.25) % 30.44);

            Console.WriteLine($"Birthdate: {birthDate:d}");
            Console.WriteLine($"Today:     {today:d}");
            Console.WriteLine($"Age:       {years} years, {months} months, {days} days");
            Console.WriteLine($"Birthdate + 10 days: {birthDate.AddDays(10):d}");
            Console.WriteLine();
        }

        static void Task6_ListAndDictionary()
        {
            List<string> fruits = new List<string> { "Apple", "Mango", "Banana" };
            fruits.Add("Orange");
            fruits.Remove("Mango");

            Console.WriteLine("Fruits in the list:");
            foreach (var fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            Dictionary<int, string> fruitDict = new Dictionary<int, string>
            {
                { 1, "Apple" },
                { 2, "Banana" },
                { 3, "Orange" }
            };

            fruitDict.Add(4, "Grapes");

            Console.WriteLine("\nFruit Dictionary:");
            foreach (var item in fruitDict)
            {
                Console.WriteLine($"ID: {item.Key}, Fruit: {item.Value}");
            }
            Console.WriteLine();
        }
    }
}
