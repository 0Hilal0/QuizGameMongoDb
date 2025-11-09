using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace QuizGame
{
    public class PlayQuizModel : INotifyPropertyChanged
    {
        public Quiz Quiz { get; set; }

        public Question CurrentQuestion { get; set; }

        public string CurrentFileName { get; set; }

        public int SelectedAnswerIndex { get; set; }

        public int CorrectAnswers { get; set; }

        public int TotalAnswered { get; set; }

        public bool IsFinished { get; set; } 
        public string ScoreText 
        {
            get
            {
                int percent = 0;
                if (TotalAnswered > 0)
                {
                   percent = (int)( (double)CorrectAnswers / TotalAnswered * 100);

                }
                return $"Rätt: {CorrectAnswers}/{TotalAnswered}({percent}%)";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;



        public async Task LoadQuizAsync(string fileName)
        {

            QuizManager quizManager = new QuizManager();

            Quiz = await quizManager.LoadFromJsonAsync(fileName);

            CurrentFileName = fileName;

            if (Quiz == null || Quiz.Questions.Count==0)
            {
                return;
            }

            CurrentQuestion = Quiz.GetRandomQuestion();
            SelectedAnswerIndex = -1;
            OnPropertyChanged(nameof(Quiz));
            OnPropertyChanged(nameof(CurrentQuestion));
        }

        public void NextQuestion(int selectedIndex)
        {
            if (CurrentQuestion == null)
            {
                return;
            }

            TotalAnswered++;
            if (CurrentQuestion.IsCorrect(selectedIndex))
            {
                CorrectAnswers++;
            }

            Quiz.Questions.Remove(CurrentQuestion);

            if (Quiz.Questions.Count == 0)
            {
                IsFinished = true;
                OnPropertyChanged(nameof(IsFinished));
                return;
            }



            CurrentQuestion = Quiz.GetRandomQuestion();
            OnPropertyChanged("CurrentQuestion");
            OnPropertyChanged("ScoreText");


        }


        public void OnPropertyChanged([CallerMemberName] string name = "")
        {
            if (PropertyChanged != null)
            {

                PropertyChanged(this, new PropertyChangedEventArgs(name));

            }
        }

        public async Task RemoveCurrentQuestionAsync()
        {

            if (CurrentQuestion == null)
            {
                return;
            }

            Quiz.Questions.Remove(CurrentQuestion);

            QuizManager manager = new QuizManager();
            await manager.SaveAsJsonAsync(Quiz, CurrentFileName);


            if (Quiz.Questions.Count > 0)
            {
                CurrentQuestion = Quiz.GetRandomQuestion();
            }
            else
            {
                CurrentQuestion = null;
            }

            OnPropertyChanged("CurrentQuestion");
            OnPropertyChanged("Quiz");
            OnPropertyChanged("ScoreText");

        }



    }
}
