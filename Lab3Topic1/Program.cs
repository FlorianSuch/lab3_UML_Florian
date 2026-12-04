using System;

namespace Lab3Uml;

public class Program
{

    static void Main(string[] args)
    {
        // always use CTRL+SHIFT+F => format your code
        Console.WriteLine("Hello World!");
        string firstSubject = "Java";
        string secondSubject = "C#";
        Console.WriteLine("Learning " + firstSubject);
        // Another way: $ + { }
        Console.WriteLine($"Then we can learn {secondSubject}");

        string college = "          EFREI          ";
        string trimedCollege = college.Trim();

        string company = "ibm";
        Console.WriteLine(company.ToUpper());

        // numbers:
        int x = 1;
        decimal y = 1.5M; // adding M for decimal
        double z = 56.67;
        float a = 89.5f; // adding f for float

        string num1 = "75";
        string num2 = "73.56";
        string total1 = num1 + num2; // 7573.56
        double total2 = int.Parse(num1) + double.Parse(num2);

        // Hard-coding the values (manually assigning true/false)
        bool liveInTo = false;
        bool workInTo = false;
        bool studyInTo = false;
        // same as with Java/JS => OR || AND && ! not
        if (liveInTo || workInTo || studyInTo)
        {
            Console.WriteLine("You can have a library card!");
        }
        else
        {
            Console.WriteLine("You cannot have a library card!");
        }

        // swithch statement:
        string fruit = "apple"; // Hard-coded example

            switch (fruit)
            {
                case "apple":
                    Console.WriteLine("The fruit is apple");
                    break;

                case "lemon":
                    Console.WriteLine("The fruit is lemon");
                    break;

                case "orange":
                    Console.WriteLine("The fruit is orange");
                    break;

                case "banana":
                    Console.WriteLine("The fruit is banana");
                    break;

                default:
                    Console.WriteLine("Hmm!, so you like " + fruit);
                    break;
            } // switch()

            // works with Arrays and Lists:

            // new array of type "string":
            // create and empty array:
            string[] namesArray = new string[4]; // max length is 4
            // we can only add 4 elements
            namesArray[0] = "Alex";
            namesArray[1] = "Sam";
            namesArray[2] = "Chow";
            namesArray[3] = "Simpson";

            // create a new list:
            string[] citiesArray = ["Toronto", "Paris", "Athen", "Blois"];

            List<string> citiesList = [];
            // adding elements to the list:
            citiesList.Add("Toronto");
            citiesList.Add("Scarborough");

            // create/declare and initialize a new array;
            List<string> colors = new List<string> { "Red", "Green", "Blue" };

    } // Main
} // class
