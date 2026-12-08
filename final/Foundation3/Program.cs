using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("101 North Main", "Rexburg", "Idaho", "USA");
        Address address2 = new Address("202 West 58 North", "Salt Lake City", "Utah", "USA");
        Address address3 = new Address("215 East 100 S", "Logan", "Utah", "USA");

        Lecture lecture = new Lecture("Lecture", "Mitosis", "Lecture on how mitosis works", "12/7/2026", "8:00 pm", address1, "Brother Burns", 150);
        Gatherings gatherings = new Gatherings("Gatherings", "Fathers and Sons trip", "Camping trip with the men of the ward.", "3/15/2027", "6:00 am", address3, "Rainy");
        Receptions receptions = new Receptions("Receptions", "Corbin and Kirstens wedding", "The wedding reception of Corbin and Kirsten Sealy", "5/3/2027", "5:30 pm", address2, "Corbin@gmail.com");

        Console.Clear();
        Console.WriteLine("");
        Console.WriteLine(lecture.GetStandardDetails());
        Console.WriteLine("");
        Console.WriteLine(lecture.GetShort());
        Console.WriteLine("");
        Console.WriteLine(lecture.GetFullLecture());
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine(gatherings.GetStandardDetails());
        Console.WriteLine("");
        Console.WriteLine(gatherings.GetShort());
        Console.WriteLine("");
        Console.WriteLine(gatherings.GetFullGethering());
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine(receptions.GetStandardDetails());
        Console.WriteLine("");
        Console.WriteLine(receptions.GetShort());
        Console.WriteLine("");
        Console.WriteLine(receptions.GetFullReception());
    }
}