using System;
using System.Threading;
 
namespace _3_day_project_2
{
    internal class Program
    {
        static Random random = new Random();
 
        static void Main(string[] args)
        {
            Console.Clear();
 
            // =========================
            // STORY
            // =========================
 
            Console.WriteLine("Whats your name?");
            string Name = Console.ReadLine() ?? "";
 
            // Forbidden names
            if (Name.ToLower() == "reid" || Name.ToLower() == "santiago")
            {
                Console.Clear();
                Say("YOU LOSE!");
                Say("You entered a forbidden name. 🤓☝️", "Alan has detected your suspicious activities.");
                Console.WriteLine("Alan: Press Enter to get fumbled, nerd 🤓...");
                Console.ReadLine();
                return;
            }
 
            string[] story =
            {
                $"{Name} you go outside to walk and meet a 7ft tall, 5 year old Alan",
                "Alan lowkey stares at you intensely",
                "Alan: yo, you think tung tung tung sahur is actually tiki tiki tuff?",
                $"{Name}: Nah, hes lowkey not tikiest of the phonk",
                "Alan: BOI WHAT DID U SAY!?",
                $"{Name}: I SAID WHAT I SAID U LIL YARA YARA",
                "Alan: BOI IMMA CLOCK YOUR AHHHH",
                "Alan slowly takes his backpack off and rolls up his sleeves",
                "Alan: Get ready to fight U beta boi"
            };
 
            foreach (string line in story)
            {
                Thread.Sleep(5000);
                Console.Clear();
                Console.WriteLine(line);
            }
 
            Thread.Sleep(3000);
            Console.Clear();
 
            // Countdown
            for (int i = 3; i >= 1; i--)
            {
                Console.WriteLine(i);
                Thread.Sleep(1000);
            }
 
            Console.WriteLine("FIGHT!");
            Thread.Sleep(1000);
 
            Health();
        }
 
        // =========================
        // HELPERS
        // =========================
 
        // Writes a line in a color
        static void Color(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
 
        // Writes a colored box with text in the middle
        static void Box(string text, ConsoleColor color)
        {
            Color("==============================", color);
            Color(text, color);
            Color("==============================", color);
            Console.WriteLine();
        }
 
        // Writes lines with a blank line between each one
        static void Say(params string[] lines)
        {
            foreach (string line in lines)
            {
                Console.WriteLine(line);
                Console.WriteLine();
            }
        }
 
        // Clears the screen and shows Alan's title + both health bars
        static void DrawScreen(int playerHealth, int alanHealth)
        {
            Console.Clear();
            Box("        BIG BOY ALAN", ConsoleColor.Gray);
            Box($"   Player Health: {playerHealth}", ConsoleColor.Green);
            Box($"   Alan Health:   {alanHealth}", ConsoleColor.Red);
        }
 
        // Prints a move's name and a random quote
        static void ShowMove(string name, ConsoleColor color, string[] quotes)
        {
            Color($"[{name}]", color);
            Console.WriteLine(quotes[random.Next(quotes.Length)]);
        }
 
        // =========================
        // HEALTH / FIGHT SYSTEM
        // =========================
 
        static void Health()
        {
            int playerHealth = 10;
            int alanHealth = 10;
 
            while (playerHealth > 0 && alanHealth > 0)
            {
                DrawScreen(playerHealth, alanHealth);
 
                // Player menu
                Console.WriteLine("-- Choose an action --");
                Color("1. Jab", ConsoleColor.Yellow);
                Color("2. Block", ConsoleColor.Cyan);
                Color("3. Uppercut", ConsoleColor.Magenta);
 
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Choice: ");
                Console.ResetColor();
 
                string action = Console.ReadLine() ?? "";
 
                // Secret 417 win
                if (action == "417")
                {
                    Console.Clear();
                    Color("==============================", ConsoleColor.DarkGreen);
                    Color("       TUNG ENDING", ConsoleColor.DarkGreen);
                    Color("==============================", ConsoleColor.DarkGreen);
                    Console.WriteLine();
                    Say("You entered the forbidden number.",
                        "417 has activated the ultimate technique. 🤓☝️",
                        "Alan has been instantly defeated.");
                    Color("YOU WIN!", ConsoleColor.DarkGreen);
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to exit...");
                    Console.ReadLine();
                    return;
                }
 
                // Check valid choice
                int playerChoice;
 
                if (!int.TryParse(action, out playerChoice) || playerChoice < 1 || playerChoice > 3)
                {
                    Console.WriteLine();
                    Console.WriteLine("Invalid choice!");
                    Thread.Sleep(1500);
                    continue;
                }
 
                // Alan random action
                int alanChoice = random.Next(1, 4);
 
                DrawScreen(playerHealth, alanHealth);
 
                // Player action
                if (playerChoice == 1) Jab();
                else if (playerChoice == 2) Block();
                else UpperCut();
 
                Thread.Sleep(1000);
 
                // Alan action
                Console.WriteLine();
 
                if (alanChoice == 1) Console.WriteLine("Alan throws a JAB!");
                else if (alanChoice == 2) Console.WriteLine("Alan raises his guard and BLOCKS!");
                else Console.WriteLine("Alan winds up an UPPERCUT!");
 
                Thread.Sleep(1000);
 
                // Combat result
                Console.WriteLine();
 
                // Jab vs Uppercut: both take damage
                if ((playerChoice == 1 && alanChoice == 3) || (playerChoice == 3 && alanChoice == 1))
                {
                    playerHealth--;
                    alanHealth--;
 
                    string[] tradeQuotes =
                    {
                        "JAB VS UPPERCUT! BOTH ATTACKS CONNECT! 🤓☝️",
                        "Erm actually 🤓☝️, neither of you thought about defense.",
                        "You both swing at the same time and somehow hit each other. 🤓☝️",
                        "The laws of boxing have been completely ignored. 🤓☝️",
                        "Your fist hits Alan while Alan's fist hits you. Incredible strategy. 🤓☝️",
                        "Both of you have decided that blocking is for NERDS. 🤓☝️",
                        "You and Alan exchange punches like two poorly programmed NPCs. 🤓☝️",
                        "SCIENCE HAS FAILED! BOTH OF YOU TAKE DAMAGE! 🤓☝️",
                        "Erm actually 🤓☝️, this is called a mutual skill issue.",
                        "You both chose violence instead of common sense. 🤓☝️"
                    };
 
                    Say(tradeQuotes[random.Next(tradeQuotes.Length)]);
                    Console.WriteLine("You lose 1 health!");
                    Console.WriteLine("Alan loses 1 health!");
                }
 
                // Same move = tie
                else if (playerChoice == alanChoice)
                {
                    if (playerChoice == 1)
                        Say("Your jabs collide. 🤓☝️", "Erm actually, two jabs cannot defeat each other.");
                    else if (playerChoice == 2)
                        Say("You both block each other. 🤓☝️", "Erm actually, neither of you accomplished anything.");
                    else
                        Say("You both throw uppercuts and somehow miss each other. 🤓☝️", "Erm actually, that was incredibly inefficient.");
                }
 
                // Player wins
                else if ((playerChoice == 2 && alanChoice == 1) || (playerChoice == 3 && alanChoice == 2))
                {
                    alanHealth--;
 
                    if (playerChoice == 2)
                        Say("You BLOCK Alan's JAB!",
                            "Erm actually 🤓☝️, Alan just punched your scientifically advanced arms.",
                            "Alan loses 1 health from the counterattack!");
                    else
                        Say("Your UPPERCUT breaks through Alan's BLOCK!",
                            "Erm actually 🤓☝️, his defense has been scientifically disproven.",
                            "Alan loses 1 health!");
                }
 
                // Alan wins
                else
                {
                    playerHealth--;
 
                    if (playerChoice == 1)
                        Say("Alan BLOCKS your JAB!",
                            "Erm actually 🤓☝️, your fist has been denied.",
                            "You lose 1 health!");
                    else
                        Say("Alan's UPPERCUT gets through your BLOCK!",
                            "Erm actually 🤓☝️, you blocked the wrong direction.",
                            "You lose 1 health!");
                }
 
                // Keep result on screen
                Thread.Sleep(3000);
            }
 
            // =========================
            // GAME OVER
            // =========================
 
            Console.Clear();
 
            if (playerHealth <= 0 && alanHealth <= 0)
                Say("You and Alan have both been defeated!", "Erm actually 🤓☝️, that's called a mutual skill issue.");
            else if (playerHealth <= 0)
                Say("You have been defeated by Alan!", "Alan stands victorious. 🤓☝️");
            else
                Say("Congratulations! You have defeated Alan!", "Alan has been scientifically humbled. 🤓☝️");
 
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
 
        // =========================
        // MOVES
        // =========================
 
        static void Jab()
        {
            ShowMove("JAB", ConsoleColor.Yellow, new string[]
            {
                "You throw a quick jab! 🤓☝️",
                "Erm actually 🤓☝️, you have selected the scientifically efficient punch.",
                "You launch a jab at Alan's goofy ahh face. 🤓☝️",
                "Your fist has entered the chat. 🤓☝️",
                "You perform the ancient technique known as punching forward. 🤓☝️",
                "You jab with the precision of a nerd correcting someone's grammar. 🤓☝️",
                "Your jab has been deployed. Please remain calm. 🤓☝️",
                "You throw a jab with absolutely unnecessary confidence. 🤓☝️"
            });
        }
 
        static void Block()
        {
            ShowMove("BLOCK", ConsoleColor.Cyan, new string[]
            {
                "You raise your guard! 🤓☝️",
                "Erm actually 🤓☝️, I have decided that getting punched is not optimal.",
                "You prepare to block Alan's goofy attack. 🤓☝️",
                "Your arms have entered defensive mode. 🤓☝️",
                "You activate the ancient technique known as 'not getting hit.' 🤓☝️",
                "You raise your guard with scientifically calculated precision. 🤓☝️",
                "Your defense has been deployed. 🤓☝️",
                "You have equipped the legendary item: YOUR ARMS. 🤓☝️"
            });
        }
 
        static void UpperCut()
        {
            ShowMove("UPPERCUT", ConsoleColor.Magenta, new string[]
            {
                "You throw an UPPERCUT! 🤓☝️",
                "Erm actually 🤓☝️, that uppercut was calculated to hit the chin.",
                "You launch an uppercut with the power of unnecessary confidence. 🤓☝️",
                "Your fist begins its journey toward the academic heavens. 🤓☝️",
                "You attempt to uninstall Alan's jaw. 🤓☝️",
                "The uppercut has been scientifically approved. 🤓☝️",
                "You deliver the forbidden vertical punch. 🤓☝️",
                "Your uppercut has entered the Alan detection zone. 🤓☝️"
            });
        }
    }
}

//Info on new variables we learnt

//------------------------------------------------------------------------------------------------------------

// DrawScreen(): clears the screen and shows Alan's title plus both health bars, so the menu and fight screens can share one method.

// Box() and Color(): Color() prints a line in a color and resets it, and Box() uses it to draw text between two ==== lines.

// Say(): prints each line you give it with a blank line after it, replacing the repeated WriteLine(); pairs.

// ShowMove(): prints a move's colored [NAME] label and one random quote from its list, so Jab(), Block(), and UpperCut() only need to hold their quotes.

// Story: the lines sit in one list, and a single foreach loop waits, clears the screen, and prints each one.