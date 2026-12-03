Console.WriteLine("\n-- Choose an action ---");
Console.WriteLine("1. Jab");
Console.WriteLine("2. Block");
Console.WriteLine("3. Uppercut");
string action = Console.ReadLine();
int playerChoice = int.Parse(action);
﻿static void Health()
    {
        int playerHealth = 10;
        int alanHealth = 10;
        bool isGameOver = false;

        while (playerHealth > 0 && alanHealth > 0)
        {
            Console.WriteLine($"Player Health: {playerHealth} | Alan Health: {alanHealth}");
        }
        if (playerChoice == alanChoice)
            {
                Console.WriteLine("Tie. *awkward silence");
            }
            else if ((playerChoice == "1" && alanChoice == "3") ||
                     (playerChoice == "2" && alanChoice == "1") ||
                     (playerChoice == "3" && alanChoice == "2"))
            {
                Console.WriteLine("Hit! Alan loses 1 health");
                alanHealth--; 
            }
            else
            {
                Console.WriteLine("Miss! You lose 1 Health");
                playerHealth--; 
            }
        if (playerHealth <= 0)
        {
            Console.WriteLine("You have been defeated by Alan!");
            bool isGameOver = true;
        }
        else if (alanHealth <= 0)
        {
            Console.WriteLine("Congratulations! You have defeated Alan!");
            bool isGameOver = true;
        }
    }

Health();
