using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10275089_Prog6221_Part1
{
    public class CyberBot
    {
        private GreetingHandler greetingHandler = new GreetingHandler();
        private QuestionHandler questionHandler = new QuestionHandler();
        private TopicInfo topicInfo = new TopicInfo();

        public void StartChat()
        {
            greetingHandler.PlayGreeting();


            Console.Write("Please enter your name: ");
            string userName = Console.ReadLine();

            string welcomeMessage = $" Hello, {userName}! I'm your Cybersecurity Awareness bot.";
            string learnMessage = " What should we learn about today?";

            int boxWidth = Math.Max(welcomeMessage.Length, learnMessage.Length) + 4;
            string border = new string('═', boxWidth);

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"╔{border}╗");
            Console.WriteLine($"║ {welcomeMessage.PadRight(boxWidth - 2)} ║");
            Console.WriteLine($"║ {learnMessage.PadRight(boxWidth - 2)} ║");
            Console.WriteLine($"╚{border}╝");
            Console.ResetColor();
            Console.WriteLine();

            questionHandler.AskPredefinedQuestions(userName);

            bool keepGoing = true;
            while (keepGoing)
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("══════════════════════════════════════════");
                Console.WriteLine("Please enter a number to select the topic that you would like to learn about:");
                Console.WriteLine("[1️]Phishing Emails");
                Console.WriteLine("[2️]Safe Password Practices");
                Console.WriteLine("[3️]Recognising Suspicious Links");
                Console.WriteLine("[4️]Exit");
                Console.WriteLine("══════════════════════════════════════════");
                Console.ResetColor();

                Console.Write("\nEnter your choice (1-4): ");
                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        topicInfo.PhishingInfo();
                        break;
                    case "2":
                        topicInfo.PasswordInfo();
                        break;
                    case "3":
                        topicInfo.SuspiciousLinksInfo();
                        break;
                    case "4":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Thank you for chatting, {userName}! Come Back Soon! :)");
                        Console.ResetColor();
                        keepGoing = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("XXX Invalid choice. Please select a valid option (1-4).\n");
                        Console.ResetColor();
                        break;
                }
            }
        }
    }
}
