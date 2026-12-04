using System;

namespace Lab3Florian;

public class GamesProgram
{
    // properties/fileds:
    // Encapsulation:
    // make our fields private => create public getters/setters
    private string userName;
    private string email;
    private string password;
    private int age;

    // In C# we can have one single property to combine both getter/setter 
    // action!!!!!
    public string UserName
    {
        get => userName;
        set => userName = value;
    }
    public string Email
    {
        get => email;
        set => email = value;
    }
    public string Password
    {
        get => password;
        set => password = value;
    }
    public int Age
    {
        get => age;
        set => age = value;
    }

    // you can do the rest based on your code example
    
    // let's make a custom constructor:
    public GamesProgram(string userName, string email, string password, int age)
    {
        // Accessing the private fields through their public proprieties:
        UserName = userName;
        Email = email;
        Password = password;
        Age = age;
    }

    public void ShowGamerInfo()
    {
        // Accessing the private field through its public property:
        Console.WriteLine("User Name: " + UserName);
        Console.WriteLine("Email: " + Email);
        Console.WriteLine("Password:" + Password);
        Console.WriteLine("Age:" + Age);
    }

    // adding some method(s):

    public string changingPassword(string newPassword)
    {
        return Password = newPassword;
    }

    public void compareGamer(GamesProgram gamer1, GamesProgram gamer2)
    {
        if (gamer1.Email == gamer2.Email)
        {
            Console.WriteLine("You have the same Email");
        }
        if (gamer1.Password == gamer2.Password)
        {
            Console.WriteLine("You have the same Password");
        }
        if (gamer1.UserName == gamer2.UserName)
        {
            Console.WriteLine("You have the same UserName");
        }
        if (gamer1.Age == gamer2.Age)
        {
            Console.WriteLine("You have the same Age");
        }
        else
        {
            Console.WriteLine("Your account can be create with those informations");
        }
    }
}
