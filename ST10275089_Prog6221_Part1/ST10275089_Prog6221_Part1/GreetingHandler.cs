using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace ST10275089_Prog6221_Part1
{
    public class GreetingHandler
    {
        public void PlayGreeting()
        {
            Thread audioThread = new Thread(PlaySoundInBackground);
            audioThread.Start();

            DisplayAsciiArt();
        }

        private void PlaySoundInBackground()
        {
            try
            {
                SoundPlayer player = new SoundPlayer("welcome.wav.wav");
                player.Play(); // Non-blocking
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" Voice greeting not found. Add 'welcome.wav' to your project folder.");
                Console.ResetColor();
            }
        }

        public void DisplayAsciiArt()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  _____       __                                      _  __       
 / ___/__ __ / /  ___  ____ ___ ___  ____ __ __ ____ (_)/ /_ __ __
/ /__ / // // _ \/ -_)/ __/(_-</ -_)/ __// // // __// // __// // /  
\___/ \_, //_.__/\__//_/  /___/\__/ \__/ \_,_//_/  /_/ \__/ \_, / 
     /___/                                                 /___/  
   ___                                                            
  / _ | _    __ ___ _ ____ ___  ___  ___  ___  ___                
 / __ || |/|/ // _ `// __// -_)/ _ \/ -_)(_-< (_-<                
/_/ |_||__,__/ \_,_//_/   \__//_//_/\__//___//___/                
   ___        __                                                  
  / _ ) ___  / /_                                                 
 / _  |/ _ \/ __/                                                 
/____/ \___/\__/                                                  
");
            Console.ResetColor();
        }
    }
}
