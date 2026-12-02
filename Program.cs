static void Health()
    {
        int playerHealth = 10;
        int alanHealth = 10;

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
                     (playerChoice == "3" && alanChoice == "1"))
            {
                Console.WriteLine("Hit! Alan loses 1 health");
                alanHealth--; 
            }
            else
            {
                Console.WriteLine("Miss! You lose 1 Health");
                playerHealth--; 
            }
    }

Health();

