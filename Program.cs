namespace _3_day_project_2
{
    using System;

    internal class Program
    {
        public Random random = new Random();
        private static void Main(string[] args)
        {
            Console.Clear();

        Console.WriteLine("Whats your name?");
        string Name = Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();


Console.WriteLine($"{Name} you go outside to walk and meet a 7ft tall 5 year old Alan");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();


Console.WriteLine("Alan lowkey stares at you intensly ");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();

Console.WriteLine("Alan: yo, you think tung tung tung sahur is actually titi tiki tuff? ");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();

Console.WriteLine($"{Name}: Nah, hes lowkey not tikiest of the phonk");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();

Console.WriteLine("Alan: BOI WHAT DID U SAY!");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();


Console.WriteLine($"{Name}: I SAID WHAT I SAID U LIL YARA YARA");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();


Console.WriteLine("Alan: BOI IMMA CLOCK YOUR AHHHH");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();


Console.WriteLine("Alan slowly takes backpack his off and rolls up his sleeves");


Thread.Sleep(2000);
Console.Clear();

Console.WriteLine("Alan: Get ready to fight U beta boi ");
Console.ReadLine() ?? "";


Thread.Sleep(2000);
Console.Clear();


for(int i = 5; i >= 0; i--)
{
    Console.WriteLine(i);
    Thread.Sleep(1000);
}

Console.WriteLine("FIGHT!");

bool Example = random.Next(1,101) == 1;


string[] quotes1 = {
    "Erm actually 🤓☝️, that was a jab.",
    "You jab Alan directly in his goofy ahh face. 🤓☝️",
    "According to my calculations, that jab was actually effective. 🤓☝️",
    "Your fist has successfully contacted Alan. Science wins. 🤓☝️",
    "Erm actually 🤓☝️, I believe you just took damage.",
    "Alan has been lightly bonked by your fist. 🤓☝️",
    "The jab connects. Alan's nerd shield has decreased. 🤓☝️",
    "You have successfully applied fist to Alan. 🤓☝️",
    "Alan has been fact-checked by your knuckles. 🤓☝️",
    "That jab was so accurate it deserves extra credit. 🤓☝️",
    };
int index1 = random.Next(quotes1.Length);
Console.WriteLine(quotes1[index1]);


string[] quotes2 = {
     "Erm actually 🤓☝️, I have decided not to get hit.",
    "You block Alan's attack with your scientifically advanced arms. 🤓☝️",
    "According to my calculations, that attack did absolutely nothing. 🤓☝️",
    "You raise your guard. Alan has been denied. 🤓☝️",
    "Erm actually 🤓☝️, your attack has been rejected.",
    "You block the attack. Your defense has passed the nerd inspection. 🤓☝️",
    "Alan hits your guard and accomplishes approximately nothing. 🤓☝️",
    "Your block was calculated to a 99.7% nerd accuracy. 🤓☝️",
    "You have activated the ancient technique known as 'blocking.' 🤓☝️",
    "Alan's attack has been stopped by basic arm technology. 🤓☝️"
    };
int index2 = random.Next(quotes2.Length);
Console.WriteLine(quotes2[index2]);

string[] quotes3 = {
       "Erm actually 🤓☝️, that was an uppercut.",
    "You uppercut Alan with the power of unnecessary confidence. 🤓☝️",
    "According to my calculations, Alan's chin was not prepared for that. 🤓☝️",
    "Your fist travels upward. Alan's health travels downward. 🤓☝️",
    "Erm actually 🤓☝️, that uppercut was objectively painful.",
    "You have successfully sent your fist toward the academic heavens. 🤓☝️",
    "Alan has been introduced to the vertical punching technique. 🤓☝️",
    "That uppercut connected with the force of an angry nerd. 🤓☝️",
    "Alan's chin has failed the uppercut examination. 🤓☝️",
    "Your uppercut has been officially certified as a bonk. 🤓☝️"
    };
int index3 = random.Next(quotes3.Length);
Console.WriteLine(quotes3[index3]);
        
        
    }

        void BlockTalk(){

        }

        void JabTalk(){

        }

        void UpperCutTalk(){

        }

        void Jab()
        {
        Console.WriteLine("[JAB]");
        JabTalk();
        }       

        void Block()
        {
        Console.WriteLine("[BLOCK]");
        BlockTalk();
        }

        void UpperCut()
        {
        Console.WriteLine("[UPPERCUT]");
        UpperCutTalk();
        }




    }
}
﻿Console.WriteLine("\n-- Choose an action ---");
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
