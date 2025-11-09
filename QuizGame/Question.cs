using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGame
{
    public class Question
    {
        public string Statement { get; set; }  // frågeställning

        public string[] Answers { get; set; } // svarsalternativ

        public int CorrectAnswer { get; set; } // index för rätt svar

        public Question()
        {
            Statement = "";
            Answers = new string[4];
            CorrectAnswer = 0;
        }

        public Question(string statement, int correctAnswer, params string[] answer) // konstruktor
        {
            Statement = statement;
            Answers = answer;
            CorrectAnswer = correctAnswer;
        }

        public bool IsCorrect(int selectedIndex) // kollar om svaret är rätt
        {
            return selectedIndex == CorrectAnswer;
        }

    }
}
