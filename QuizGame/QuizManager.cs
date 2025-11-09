using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace QuizGame
{
    public class QuizManager
    {

        public async Task SaveAsJsonAsync(Quiz quiz, string fileName) //spara quiz som json fil asynkront
        {

            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuizGame"); // skapa mapp för appdata
            Directory.CreateDirectory(folder); // skapa mappen om den inte finns

            string filePath = Path.Combine(folder, fileName); // fullständig sökväg till filen
            using FileStream stream = new FileStream(filePath, FileMode.Create); // öppnar filström för skrivning, skriveröver om filen finns
            await JsonSerializer.SerializeAsync(stream, quiz); // konvertera quiz-objektet till json och sparar asynkront till filen

        }

        public async Task<Quiz> LoadFromJsonAsync(string fileName) //ladda quiz från json fil asynkront
        {

            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuizGame"); // skapa mapp för appdata
            string filePath = Path.Combine(folder, fileName); // bygger fullständig sökväg till filen

            if (!File.Exists(filePath))
            {
                return null;
            }

            await Task.Delay(100);
            using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite); // öppnar filström för läsning
            return await JsonSerializer.DeserializeAsync<Quiz>(stream); // Läser in Json och omvandler det till ett Quiz-objekt
        }


        public List<string> GetAllQuizFiles()
        {
            List<string> quizFiles = new List<string>();


            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuizGame");

            if (!Directory.Exists(folder))
            {
                return quizFiles;
            }

            string[] files = Directory.GetFiles(folder, "*.json");

            foreach (string file in files)
            {
                quizFiles.Add(Path.GetFileName(file));
            }

            return quizFiles;

        }
        



    }
}
