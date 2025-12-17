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
    /// Interaction logic for EditQuizControl.xaml
    /// </summary>
    public partial class EditQuizControl : UserControl
    {
        private Quiz currentQuiz { get; set; }

        private string currentFileName { get; set; }

        private readonly QuizManager _quizManager;
        public EditQuizControl()
        {
            InitializeComponent();
            _quizManager = new QuizManager();
            Loaded += EditQuizControl_Loaded;
            QuizFileComboBox.SelectionChanged += QuizFileComboBox_SelectionChanged;
            QuestionsListBox.SelectionChanged += QuestionListBox_SelectionChanged;
        }

        private async void EditQuizControl_Loaded(object sender, RoutedEventArgs e)
        {
            var quizzes = await _quizManager.LoadAllQuizzesAsync();

            var quizTitles = quizzes.Select(q => q.Title).ToList();
            quizTitles.Insert(0, "Ladda quiz");

            QuizFileComboBox.ItemsSource = quizTitles;

        }

        private async void QuizFileComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {


            if (QuizFileComboBox.SelectedItem == null)
            {
                return;
            }

            string selectedFile = QuizFileComboBox.SelectedItem.ToString();

            currentFileName = selectedFile;

            if (selectedFile == "Ladda quiz")
            {
                return;
            }

            currentQuiz = await _quizManager.LoadQuizAsync(selectedFile);
            if (currentQuiz == null)
            {
                MessageBox.Show("Quiz could not be loaded");
            }

            QuestionsListBox.ItemsSource = currentQuiz.Questions;

        }


        private async void SaveQuestion_Click(object sender, RoutedEventArgs e)
        {

            if (QuestionsListBox.SelectedItem == null)
            {
                return;
            }

            Question selectedQuestion = (Question)QuestionsListBox.SelectedItem;

            selectedQuestion.Statement = QuestionTextBox.Text;

            selectedQuestion.Answers[0] = Answer1TextBox.Text;
            selectedQuestion.Answers[1] = Answer2TextBox.Text;
            selectedQuestion.Answers[2] = Answer3TextBox.Text;
            selectedQuestion.Answers[3] = Answer4TextBox.Text;

            if (Answer1Radio.IsChecked == true)
            {
                selectedQuestion.CorrectAnswer = 0;
            }
            if (Answer2Radio.IsChecked == true)
            {
                selectedQuestion.CorrectAnswer = 1;
            }
            if (Answer3Radio.IsChecked == true)
            {
                selectedQuestion.CorrectAnswer = 2;
            }
            if (Answer4Radio.IsChecked == true)
            {
                selectedQuestion.CorrectAnswer = 3;
            }


            await _quizManager.SaveQuizAsync(currentQuiz);

            QuestionsListBox.ItemsSource = null;
            QuestionsListBox.ItemsSource = currentQuiz.Questions;
        }

        private async void RemoveQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (QuestionsListBox.SelectedItem == null)
            {
                return;
            }

            Question selectedQuestion = (Question)QuestionsListBox.SelectedItem;

            currentQuiz.Questions.Remove(selectedQuestion);

            QuestionsListBox.ItemsSource = null;

            QuestionsListBox.ItemsSource = currentQuiz.Questions;



            await _quizManager.SaveQuizAsync(currentQuiz);


        }






        private void QuestionListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (QuestionsListBox.SelectedItem != null)
            {
                Question selectedQuestion = (Question)QuestionsListBox.SelectedItem;

                QuestionTextBox.Text = selectedQuestion.Statement;

                Answer1TextBox.Text = selectedQuestion.Answers[0];
                Answer2TextBox.Text = selectedQuestion.Answers[1];
                Answer3TextBox.Text = selectedQuestion.Answers[2];
                Answer4TextBox.Text = selectedQuestion.Answers[3];

                Answer1Radio.IsChecked = selectedQuestion.CorrectAnswer == 0;
                Answer2Radio.IsChecked = selectedQuestion.CorrectAnswer == 1;
                Answer3Radio.IsChecked = selectedQuestion.CorrectAnswer == 2;
                Answer4Radio.IsChecked = selectedQuestion.CorrectAnswer == 3;

            }


        }

        private async void BackButton_Click(Object sender, RoutedEventArgs e)
        {
            MainWindow window = (MainWindow)Application.Current.MainWindow;

            window.MainContent.Content = null;

        }


        private async void AddQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuiz == null)
            {
                MessageBox.Show("Ladda ett quiz först.");
                return;
            }

            var newQuestion = new Question("Ny fråga", 0, "Svar 1", "Svar 2", "Svar 3", "Svar 4");
            currentQuiz.Questions.Add(newQuestion);

            QuestionsListBox.ItemsSource = null;
            QuestionsListBox.ItemsSource = currentQuiz.Questions;

            await _quizManager.SaveQuizAsync(currentQuiz);

        }


    }
}
