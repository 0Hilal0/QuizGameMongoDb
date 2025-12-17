using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGame
{
    public class Quiz
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Title { get; set; }
        public List<Question> Questions { get; set; }
        public Random Randomizer { get; set; }

        public Quiz() // Krävs för att json-serialisering ska fungera
        {
            Title = "";
            Questions = new List<Question>();
            Randomizer = new Random();
        }
        public Quiz(string title = "") // konstruktor, används vid skapande av nytt quiz
        {
            Title = title;
            Questions = new List<Question>();
            Randomizer = new Random();
        }


        public Question GetRandomQuestion() // hämtar en slumpmässig fråga från quizet
        {
            int index = Randomizer.Next(0, Questions.Count);
            return Questions[index];
        }


        public void AddQuestion(string statement, int correctAnswer, params string[] answer) // lägger till en fråga i quizet
        {

            Question q = new Question(statement, correctAnswer, answer);
            Questions.Add(q);


        }


    }
}
