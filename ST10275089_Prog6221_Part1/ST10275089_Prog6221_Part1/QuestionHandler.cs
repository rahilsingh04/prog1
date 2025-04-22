using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10275089_Prog6221_Part1
{
    public class QuestionHandler
    {
        public void AskPredefinedQuestions(string userName)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nBefore we begin, {userName}, you can ask me one of the following questions:");
            Console.WriteLine("- How are you?");
            Console.WriteLine("- Why is cybersecurity important?");
            Console.WriteLine("- How do you know all this stuff?");
            Console.WriteLine("Or just press Enter to skip.\n");
            Console.ResetColor();

            Console.Write("Ask me a question: ");
            string question = Console.ReadLine().Trim().ToLower();

            switch (question)
            {
                case "how are you?":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Not sure.");
                    break;
                case "why is cybersecurity important?":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Cybersecurity helps protect our data and privacy. It is an important topic in today's world.");
                    break;
                case "how do you know all this stuff?":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("I wouldn't know.");
                    break;
                case "":
                    Console.WriteLine("No problem, let's jump right in!\n");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Hmm... I only know how to answer those three questions for now. Sorry :(");
                    break;
            }

            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
