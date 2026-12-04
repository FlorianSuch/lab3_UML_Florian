using System;

namespace Lab3Florian
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GamesProgram gamer1 = new GamesProgram("Lukydemon", "lukydemon@gmail.com", "lukydemon1234", 20);
            GamesProgram gamer2 = new GamesProgram("Lukydemon", "lukydemon@gmail.com", "lukydemon1234", 20);
            GamesProgram gamer3 = new GamesProgram("Theo", "theo@gmail.com", "theoL", 21);

            gamer1.ShowGamerInfo();
            gamer1.changingPassword("lukydemon00000");
            gamer1.ShowGamerInfo();

            Console.WriteLine("Compare gamer1 and gamer2 :");
            gamer1.compareGamer(gamer1, gamer2);

            Console.WriteLine("Compare gamer2 and gamer3 :");
            gamer2.compareGamer(gamer2, gamer3);


        }
    }
}
