using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuizGame
{
    /// <summary>
    /// Interaction logic for CreateQuizControl.xaml
    /// </summary>
    public partial class CreateQuizControl : UserControl
    {
        public CreateQuizControl()
        {
            InitializeComponent();
            questions = new List<Question>();

            AddQuestionButton.Click += AddQuestionButton_Click;
            SaveQuizButton.Click += SaveQuizButton_Click;
            
        }

        private List<Question> questions;

        private void AddQuestionButton_Click(object sender, RoutedEventArgs e)
        {
            string questionsText = QuestionsTextBox.Text;

            var answers = new[]
            {
                Answer1TextBox.Text,
                Answer2TextBox.Text,
                Answer3TextBox.Text,
                Answer4TextBox.Text
            };

            var radios = new[] { Answer1Radio, Answer2Radio, Answer3Radio, Answer4Radio };

            int correctIndex = Array.FindIndex(radios, r => r.IsChecked == true);

            if (correctIndex == -1)
            {
                MessageBox.Show("Välj vilket alternativ som är rätt");
                return;
            }

            questions.Add(new Question(questionsText, correctIndex, answers));

            QuestionsListBox.ItemsSource = null;
            QuestionsListBox.ItemsSource = questions;

            QuestionsTextBox.Clear();
            foreach (var t in new[] {Answer1TextBox, Answer2TextBox, Answer3TextBox, Answer4TextBox})
            {
                t.Clear();
            }
            foreach (var r in radios)
            {
                r.IsChecked = false;
            }

        }

        private async void SaveQuizButton_Click(object sender, RoutedEventArgs e)
        {
            string quizName = QuizNameTextBox.Text;

            if (string.IsNullOrWhiteSpace(quizName))
            {
                MessageBox.Show("Skriv in ett namn på quizet");
                return;
            }

            Quiz quiz = new Quiz(quizName);

            quiz.Questions = questions;

            var manager = new QuizManager();
            await manager.SaveAsJsonAsync(quiz, quiz.Title + ".json");



            MessageBox.Show("Quiz sparat");


        }

        private void BackButton_Click(Object sender, RoutedEventArgs e)
        {
            MainWindow window = (MainWindow)Application.Current.MainWindow;
            window.MainContent.Content = null;
        }




    }
}
