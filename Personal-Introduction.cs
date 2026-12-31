
using System;

// =================================
// Personal Introduction
// Created by Farshid Hosseini
// =================================

class Program
{
    static void Main()
    {
        string name = "Farshid Hosseini";
        string username = "MfarshidH";
        string field = "Computer Engineering Student";

        string[] interests =
        {
            "Programming",
            "Web Development",
            "Artificial Intelligence"
        };

        Console.WriteLine("================================");
        Console.WriteLine("       PERSONAL INTRODUCTION");
        Console.WriteLine("================================");

        Console.WriteLine($"\nName: {name}");
        Console.WriteLine($"Username: {username}");
        Console.WriteLine($"Field: {field}");

        Console.WriteLine("\nMy Interests:");

        for (int i = 0; i < interests.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {interests[i]}");
        }

        Console.WriteLine("\nSocial Media:");

        Console.WriteLine("GitHub: https://github.com/MfarshidH");
        Console.WriteLine("Instagram: https://www.instagram.com/m_farshid_h");
        Console.WriteLine("Telegram: https://t.me/M_farshid_H");
        Console.WriteLine("X: https://x.com/M_farshid_H");

        Console.WriteLine("\n================================");
        Console.WriteLine("     Thanks for Visiting!");
        Console.WriteLine("================================");
    }
}
