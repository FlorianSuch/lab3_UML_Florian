using System;

namespace MyApp;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Working with methods!");

        // we need to call/run/execute our meethod(s);
        double lbValue = 32;
        double kgValue = ConvertLbToKg(lbValue);

    } // Main

    // Methods : inside our class but outside the Main() method

    // Method converting the mass in LB to Kg:
    // Formula: for an approximate result, divide the mass value by 2.20462262
    public static double ConvertLbToKg(double lb)
    {
        double kg = lb / 2.20462262;
        return kg;
    }

} // class
