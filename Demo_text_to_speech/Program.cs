using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Speech.Synthesis; //This converting text to speech  

namespace Demo_text_to_speech
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create a new instance of the  SpeechSynthesizer class
            SpeechSynthesizer synthesizer=new SpeechSynthesizer(); // creating an object of the SpeechSynthesizer class
            
            Console.WriteLine("enter the text what you want to convert the speech");
            string text=Console.ReadLine();//reading the text from the console
            synthesizer.Speak(text);//converting the text to speech 
            //changine the voice of the synthesizer into other
            //synthesizer.SelectVoiceByHints(VoiceGender.Female);
            synthesizer.SetOutputToWaveFile("output.wav");
        }
    }
}
