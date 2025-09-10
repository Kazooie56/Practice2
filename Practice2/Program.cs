using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Practice2
{
    internal class Program
    {
        static string studioName = "Timnendo ©";
        static string gameTitle = "Water Emblem";
        static float score = 0;
        static string characterName = "Zephiel";
        static int health = 55;
        static int attack = 35;
        static int speed = 16;
        static int defense = 38;
        static int shield = 24;
        static int lives = 1;
        static int scoreMultiplier = 1;

        static void Main(string[] args)
        {
            ////Console.WriteLine($"My Character's name is {characterName}. I have {health} health.");
            Console.WriteLine(gameTitle + " by " + studioName + ". Press any key to continue.");
            Console.ReadKey();
            Console.Clear();


            ShowHUD();
            Console.WriteLine("Challenge the hero of legend quest begins!");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.Clear();

            ShowHUD();
            Console.WriteLine("Zephiel initiates combat with Archer!");
            Console.WriteLine("Zephiel's Two-handed sword deals 38 damage.");
            Console.WriteLine("Archer is defeated.");
            Console.WriteLine("Enemy Cavalry moves.");
            Console.WriteLine("Cavalry initiates combat with Zephiel!");
            Console.WriteLine("Cavalry's Iron Lance deals 12 damage to Zephiel. Press any key to proceed.");
            Console.ReadKey();
            Console.Clear();

            TakeDamage(12);
            score += 100;
            scoreMultiplier += 1;
            ShowHUD();
            Console.WriteLine("Zephiel retaliates against Cavalry!");
            Console.WriteLine("Zephiel's Two-handed sword deals 25 damage against Cavalry");
            Console.WriteLine("Enemy Knight moves.");
            Console.WriteLine("Enemy Mage moves.");
            Console.WriteLine("Mage initiates combat with Zephiel");
            Console.WriteLine("Enemy Hero of Legend moves.");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();
            Console.Clear();

            score += 48;
            ShowHUD();
            Console.WriteLine("Zephiel's creator ran out of time!");
            Console.WriteLine("Hand of God initiates combat with Zephiel!!!");
            Console.WriteLine("Hand of God's Lightning deals 88 damage to Zephiel. CRITICAL HIT!!! Press any key to proceed.");
            Console.ReadKey();
            Console.Clear();

            health -= 43;
            lives -= 1;
            Console.WriteLine("Zepiel is defeated.");
            Console.WriteLine("GAME OVER. Press any key to find your score.");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Archer killed");
            Console.WriteLine("Cavalry hit");
            Console.WriteLine("100 + 48.");
            AddScore(148, 2);
        }

        static void ShowHUD()
        {
            Console.WriteLine("{0,0}{1,15}{2,14}{3,14}{4,14}{5,14}{6,15}{7,15}{8,20}", characterName, "Health:" + health, "Attack:" + attack, "Speed:" + speed, "Defense:" + defense, "Shield:" + shield, "Lives:" + lives, "Score:" + score, "Score Multiplier:" + scoreMultiplier);
        }

        static void TakeDamage(int damage)
        {
            health -= damage;
        }

        static void AddScore(int scoreToAdd, int scoreMultiplier)
        {
            
            Console.WriteLine(scoreToAdd + " x " + scoreMultiplier);
            int TotalScoreToAdd = scoreToAdd * scoreMultiplier;
            score = TotalScoreToAdd;
            Console.WriteLine("Total Score: " + score + "! New Record!");
        }
    }
}
