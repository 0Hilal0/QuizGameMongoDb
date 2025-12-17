using Microsoft.VisualBasic;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace QuizGame
{
    public class QuizManager
    {
        private readonly IMongoCollection<Quiz> quizzes;

        public QuizManager()
        {
            //Hämnta connection string
            var connectionString = Environment.GetEnvironmentVariable("MONGODB_URI");

            //kollar om string är empty
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("MONGODB_URI is not set");
            }

            //skapaar client
            var client = new MongoClient(connectionString);

            //hämta databas
            var dataBase = client.GetDatabase("QuizDataBase");

            //hämta collection
            quizzes = dataBase.GetCollection<Quiz>("Quizzes");

        }
        

        public async Task SaveQuizAsync(Quiz quiz) 
        {

            if (quiz == null)
            {
                throw new ArgumentNullException(nameof(quiz));
            }
            

            var filter = Builders<Quiz>.Filter.Eq(q => q.Title, quiz.Title);

            var option = new ReplaceOptions { IsUpsert = true };

            await quizzes.ReplaceOneAsync(filter, quiz, option);


            
        }

        public async Task<Quiz?> LoadQuizAsync(string title)
        {
            if (title == null)
            {
                throw new ArgumentNullException(nameof(title));
            }

            var filter = Builders<Quiz>.Filter.Eq(q => q.Title, title);

            var result = await quizzes.Find(filter).FirstOrDefaultAsync();

            return result;
        }


        public async Task <List<Quiz>> LoadAllQuizzesAsync()
        {
            var filter = Builders<Quiz>.Filter.Empty;

            var result = await quizzes.Find(filter).ToListAsync();

            return result;


        }


        public async Task DeleteQuizAsync(string title)
        {
            if (title == null)
            {
                throw new ArgumentNullException(nameof(title));
            }

            var filter = Builders<Quiz>.Filter.Eq(q => q.Title, title);

            await quizzes.DeleteOneAsync(filter);
        }

    }
}
