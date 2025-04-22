using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10275089_Prog6221_Part1
{
    public class TopicInfo
    {
        public void PhishingInfo()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Phishing Emails");
            string[] tips = {
                "Phishing emails are fake messages that try to trick you into giving away personal information.",
                "Safety Tips:",
                "- Don’t click on suspicious links.",
                "- Check the sender’s email address.",
                "- Never share personal information via email."
            };
            DisplayTipsWithBox(tips, ConsoleColor.Green);
        }

        public void PasswordInfo()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Safe Password Practices");
            string[] tips = {
                "Using strong, unique passwords helps protect your accounts.",
                "Safety Tips:",
                "- Use a mix of uppercase, lowercase, numbers, and symbols.",
                "- Avoid using the same password on multiple websites.",
                "- Change your passwords regularly."
            };
            DisplayTipsWithBox(tips, ConsoleColor.Blue);
        }

        public void SuspiciousLinksInfo()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Recognising Suspicious Links");
            string[] tips = {
                "Cybercriminals often use links to infect your device or steal your information.",
                "Safety Tips:",
                "- Hover over links to check the real URL.",
                "- Don’t click links from unknown or unexpected sources.",
                "- Be cautious with shortened URLs like bit.ly or tinyurl."
            };
            DisplayTipsWithBox(tips, ConsoleColor.Magenta);
        }

        private void DisplayTipsWithBox(string[] lines, ConsoleColor borderColor)
        {
            int width = 0;
            foreach (string line in lines)
                if (line.Length > width) width = line.Length;

            width += 4;
            string border = new string('═', width);

            Console.ForegroundColor = borderColor;
            Console.WriteLine($"╔{border}╗");
            foreach (string line in lines)
            {
                Console.WriteLine($"║ {line.PadRight(width - 2)} ║");
            }
            Console.WriteLine($"╚{border}╝\n");
            Console.ResetColor();
        }
    }
}
