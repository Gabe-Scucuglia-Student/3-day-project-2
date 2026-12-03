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

            // =========================
            // FORBIDDEN NAMES
            // =========================

            if (Name.ToLower() == "reid" || Name.ToLower() == "santiago")
            {
                Console.Clear();
                Console.WriteLine("YOU LOSE!");
                Console.WriteLine();
                Console.WriteLine("You entered a forbidden name. 🤓☝️");
                Console.WriteLine("Alan has detected your suspicious activities.");
                Console.WriteLine();
                Console.WriteLine("Alan: Press Enter to get fumbled, nerd 🤓...");
                Console.ReadLine();
                return;
            }

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine($"{Name} you go outside to walk and meet a 7ft tall, 5 year old Alan");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine("Alan lowkey stares at you intensely");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine("Alan: yo, you think tung tung tung sahur is actually tiki tiki tuff?");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine($"{Name}: Nah, hes lowkey not tikiest of the phonk");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine("Alan: BOI WHAT DID U SAY!?");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine($"{Name}: I SAID WHAT I SAID U LIL YARA YARA");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine("Alan: BOI IMMA CLOCK YOUR AHHHH");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine("Alan slowly takes his backpack off and rolls up his sleeves");

            Thread.Sleep(3000);
            Console.Clear();

            Console.WriteLine("Alan: Get ready to fight U beta boi");

            Thread.Sleep(3000);
            Console.Clear();

            // =========================
            // COUNTDOWN
            // =========================

            for (int i = 3; i >= 1; i--)
            {
                Console.WriteLine(i);
                Thread.Sleep(1000);
            }

            Console.WriteLine("FIGHT!");
            Thread.Sleep(1000);

            // Start the fight
            Health();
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
                Console.Clear();

                // =========================
                // ALAN TITLE
                // =========================

                Console.ForegroundColor = ConsoleColor.Gray;

                Console.WriteLine("==============================");
                Console.WriteLine("        BIG BOY ALAN");
                Console.WriteLine("==============================");

                Console.ResetColor();

                Console.WriteLine();

                // =========================
                // PLAYER HEALTH
                // =========================

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("==============================");
                Console.WriteLine($"   Player Health: {playerHealth}");
                Console.WriteLine("==============================");

                Console.ResetColor();

                Console.WriteLine();

                // =========================
                // ALAN HEALTH
                // =========================

                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("==============================");
                Console.WriteLine($"   Alan Health:   {alanHealth}");
                Console.WriteLine("==============================");

                Console.ResetColor();

                Console.WriteLine();

                // =========================
                // PLAYER MENU
                // =========================

                Console.WriteLine("-- Choose an action --");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("1. Jab");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("2. Block");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("3. Uppercut");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Choice: ");
                Console.ResetColor();

                string action = Console.ReadLine() ?? "";

                // =========================
                // SECRET 417 WIN
                // =========================

                if (action == "417")
                {
                    Console.Clear();

                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine("==============================");
                    Console.WriteLine("       TUNG ENDING");
                    Console.WriteLine("==============================");
                    Console.ResetColor();

                    Console.WriteLine();
                    Console.WriteLine("You entered the forbidden number.");
                    Console.WriteLine();
                    Console.WriteLine("417 has activated the ultimate technique. 🤓☝️");
                    Console.WriteLine("Alan has been instantly defeated.");
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine("YOU WIN!");
                    Console.WriteLine();
                    Console.ResetColor();
                    Console.WriteLine("Press Enter to exit...");

                    Console.ReadLine();
                    return;
                }

                int playerChoice;

                // =========================
                // CHECK VALID CHOICE
                // =========================

                if (!int.TryParse(action, out playerChoice) ||
                    playerChoice < 1 ||
                    playerChoice > 3)
                {
                    Console.WriteLine();
                    Console.WriteLine("Invalid choice!");
                    Thread.Sleep(1500);
                    continue;
                }

                // =========================
                // ALAN RANDOM ACTION
                // =========================

                int alanChoice = random.Next(1, 4);

                Console.Clear();

                // =========================
                // ALAN TITLE
                // =========================

                Console.ForegroundColor = ConsoleColor.Gray;

                Console.WriteLine("==============================");
                Console.WriteLine("        BIG BOY ALAN");
                Console.WriteLine("==============================");

                Console.ResetColor();

                Console.WriteLine();

                // =========================
                // PLAYER HEALTH
                // =========================

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("==============================");
                Console.WriteLine($"   Player Health: {playerHealth}");
                Console.WriteLine("==============================");

                Console.ResetColor();

                Console.WriteLine();

                // =========================
                // ALAN HEALTH
                // =========================

                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("==============================");
                Console.WriteLine($"   Alan Health:   {alanHealth}");
                Console.WriteLine("==============================");

                Console.ResetColor();

                Console.WriteLine();

                // =========================
                // PLAYER ACTION
                // =========================

                if (playerChoice == 1)
                {
                    Jab();
                }
                else if (playerChoice == 2)
                {
                    Block();
                }
                else if (playerChoice == 3)
                {
                    UpperCut();
                }

                Thread.Sleep(1000);

                // =========================
                // ALAN ACTION
                // =========================

                Console.WriteLine();

                if (alanChoice == 1)
                {
                    Console.WriteLine("Alan throws a JAB!");
                }
                else if (alanChoice == 2)
                {
                    Console.WriteLine("Alan raises his guard and BLOCKS!");
                }
                else
                {
                    Console.WriteLine("Alan winds up an UPPERCUT!");
                }

                Thread.Sleep(1000);

                // =========================
                // COMBAT RESULT
                // =========================

                Console.WriteLine();

                // ==========================================
                // JAB VS UPPERCUT
                // BOTH TAKE DAMAGE
                // ==========================================

                if (
                    (playerChoice == 1 && alanChoice == 3) ||
                    (playerChoice == 3 && alanChoice == 1)
                )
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

                    int tradeIndex = random.Next(tradeQuotes.Length);

                    Console.WriteLine(tradeQuotes[tradeIndex]);

                    Console.WriteLine();

                    Console.WriteLine("You lose 1 health!");
                    Console.WriteLine("Alan loses 1 health!");
                }

                // ==========================================
                // SAME MOVE = TIE
                // ==========================================

                else if (playerChoice == alanChoice)
                {
                    if (playerChoice == 1)
                    {
                        Console.WriteLine("Your jabs collide. 🤓☝️");

                        Console.WriteLine();

                        Console.WriteLine("Erm actually, two jabs cannot defeat each other.");
                    }
                    else if (playerChoice == 2)
                    {
                        Console.WriteLine("You both block each other. 🤓☝️");

                        Console.WriteLine();

                        Console.WriteLine("Erm actually, neither of you accomplished anything.");
                    }
                    else
                    {
                        Console.WriteLine("You both throw uppercuts and somehow miss each other. 🤓☝️");

                        Console.WriteLine();

                        Console.WriteLine("Erm actually, that was incredibly inefficient.");
                    }
                }

                // ==========================================
                // PLAYER WINS
                // ==========================================

                else if (
                    (playerChoice == 2 && alanChoice == 1) ||
                    (playerChoice == 3 && alanChoice == 2)
                )
                {
                    alanHealth--;

                    if (playerChoice == 2 && alanChoice == 1)
                    {
                        Console.WriteLine("You BLOCK Alan's JAB!");

                        Console.WriteLine();

                        Console.WriteLine(
                            "Erm actually 🤓☝️, Alan just punched your scientifically advanced arms."
                        );

                        Console.WriteLine();

                        Console.WriteLine("Alan loses 1 health from the counterattack!");
                    }
                    else if (playerChoice == 3 && alanChoice == 2)
                    {
                        Console.WriteLine("Your UPPERCUT breaks through Alan's BLOCK!");

                        Console.WriteLine();

                        Console.WriteLine(
                            "Erm actually 🤓☝️, his defense has been scientifically disproven."
                        );

                        Console.WriteLine();

                        Console.WriteLine("Alan loses 1 health!");
                    }
                }

                // ==========================================
                // ALAN WINS
                // ==========================================

                else
                {
                    playerHealth--;

                    if (playerChoice == 1 && alanChoice == 2)
                    {
                        Console.WriteLine("Alan BLOCKS your JAB!");

                        Console.WriteLine();

                        Console.WriteLine(
                            "Erm actually 🤓☝️, your fist has been denied."
                        );

                        Console.WriteLine();

                        Console.WriteLine("You lose 1 health!");
                    }
                    else if (playerChoice == 2 && alanChoice == 3)
                    {
                        Console.WriteLine("Alan's UPPERCUT gets through your BLOCK!");

                        Console.WriteLine();

                        Console.WriteLine(
                            "Erm actually 🤓☝️, you blocked the wrong direction."
                        );

                        Console.WriteLine();

                        Console.WriteLine("You lose 1 health!");
                    }
                }

                // ==========================================
                // KEEP RESULT ON SCREEN
                // ==========================================

                Thread.Sleep(3000);
            }

            // =========================
            // GAME OVER
            // =========================

            Console.Clear();

            if (playerHealth <= 0 && alanHealth <= 0)
            {
                Console.WriteLine("You and Alan have both been defeated!");

                Console.WriteLine();

                Console.WriteLine(
                    "Erm actually 🤓☝️, that's called a mutual skill issue."
                );
            }
            else if (playerHealth <= 0)
            {
                Console.WriteLine("You have been defeated by Alan!");

                Console.WriteLine();

                Console.WriteLine(
                    "Alan stands victorious. 🤓☝️"
                );
            }
            else if (alanHealth <= 0)
            {
                Console.WriteLine("Congratulations! You have defeated Alan!");

                Console.WriteLine();

                Console.WriteLine(
                    "Alan has been scientifically humbled. 🤓☝️"
                );
            }

            Console.WriteLine();
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }

        // =========================
        // JAB
        // =========================

        static void Jab()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[JAB]");
            Console.ResetColor();

            string[] quotes1 =
            {
                "You throw a quick jab! 🤓☝️",
                "Erm actually 🤓☝️, you have selected the scientifically efficient punch.",
                "You launch a jab at Alan's goofy ahh face. 🤓☝️",
                "Your fist has entered the chat. 🤓☝️",
                "You perform the ancient technique known as punching forward. 🤓☝️",
                "You jab with the precision of a nerd correcting someone's grammar. 🤓☝️",
                "Your jab has been deployed. Please remain calm. 🤓☝️",
                "You throw a jab with absolutely unnecessary confidence. 🤓☝️"
            };

            int index = random.Next(quotes1.Length);

            Console.WriteLine(quotes1[index]);
        }

        // =========================
        // BLOCK
        // =========================

        static void Block()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[BLOCK]");
            Console.ResetColor();

            string[] quotes2 =
            {
                "You raise your guard! 🤓☝️",
                "Erm actually 🤓☝️, I have decided that getting punched is not optimal.",
                "You prepare to block Alan's goofy attack. 🤓☝️",
                "Your arms have entered defensive mode. 🤓☝️",
                "You activate the ancient technique known as 'not getting hit.' 🤓☝️",
                "You raise your guard with scientifically calculated precision. 🤓☝️",
                "Your defense has been deployed. 🤓☝️",
                "You have equipped the legendary item: YOUR ARMS. 🤓☝️"
            };

            int index = random.Next(quotes2.Length);

            Console.WriteLine(quotes2[index]);
        }

        // =========================
        // UPPERCUT
        // =========================

        static void UpperCut()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("[UPPERCUT]");
            Console.ResetColor();

            string[] quotes3 =
            {
                "You throw an UPPERCUT! 🤓☝️",
                "Erm actually 🤓☝️, that uppercut was calculated to hit the chin.",
                "You launch an uppercut with the power of unnecessary confidence. 🤓☝️",
                "Your fist begins its journey toward the academic heavens. 🤓☝️",
                "You attempt to uninstall Alan's jaw. 🤓☝️",
                "The uppercut has been scientifically approved. 🤓☝️",
                "You deliver the forbidden vertical punch. 🤓☝️",
                "Your uppercut has entered the Alan detection zone. 🤓☝️"
            };

            int index = random.Next(quotes3.Length);

            Console.WriteLine(quotes3[index]);
        }
    }
}