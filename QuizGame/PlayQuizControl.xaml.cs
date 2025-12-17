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
    /// Interaction logic for PlayQuizModel.xaml
    /// </summary>
    public partial class PlayQuizControl : UserControl
    {
        public PlayQuizModel ViewModel { get; set; }

        private readonly QuizManager _quizManager;

        public PlayQuizControl(string quizFileName)
        {
            InitializeComponent();
            InitializeComponent();

            _quizManager = new QuizManager();
            ViewModel = new PlayQuizModel();
            DataContext = ViewModel;

            Loaded += PlayQuizControl_Loaded;
        }

        private async void PlayQuizControl_Loaded(object sender, RoutedEventArgs e)
        {
            var quizList = await _quizManager.LoadAllQuizzesAsync();
            List<string> quizFiles = quizList.Select(q => q.Title).ToList();
            quizFiles.Insert(0, "Ladda quiz");
            QuizFileComboBox.ItemsSource = quizFiles;
        }
        private async void QuizFileComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (QuizFileComboBox.SelectedItem == null)
            {
                return;
            }

            string selectedFile = QuizFileComboBox.SelectedItem.ToString();


            if (selectedFile == "Ladda quiz")
            {
                return;
            }

            await ViewModel.LoadQuizAsync(selectedFile);


        }
       


        private async Task LoadAndCheckAsync(string file)
        {
            await ViewModel.LoadQuizAsync(file);

            if (ViewModel.Quiz == null)
            {
                MessageBox.Show($"Quiz {file} kunde inte laddas");
            }
            else
            {
                MessageBox.Show($"Quiz {ViewModel.Quiz.Title} laddades, Antal frågopr {ViewModel.Quiz.Questions.Count}");
            }
        }

        private async void AnswerButton_Click(object sender, RoutedEventArgs e) // AnswerButton_Click
        {
            if (ViewModel.Quiz == null || ViewModel.CurrentQuestion == null)
            {
                return;
            }

            Button button = sender as Button; 
            int selectedIndex = int.Parse((sender as Button).Tag.ToString());// Get selected answer index from button tag

            bool isCorrect = ViewModel.CurrentQuestion.IsCorrect(selectedIndex); // Check if the selected answer is correct

            if (isCorrect == true) // Change background color based on correctness
            {
                MainGrid.Background = Brushes.Green;
            }
            else
            {
                MainGrid.Background = Brushes.Red;
            }
            await Task.Delay(300);
            MainGrid.Background = (Brush)new BrushConverter().ConvertFrom("#0A192F");

            
            ViewModel.NextQuestion(selectedIndex);

            if (ViewModel.IsFinished) // Show end screen if quiz is finished
            {
                EndScreen.Visibility = Visibility.Visible;

                QuizFileComboBox.Visibility = Visibility.Collapsed;
                QuestionTextBlock.Visibility = Visibility.Collapsed;
                AnswersGrid.Visibility = Visibility.Collapsed;
                ScoreTextBlock.Visibility = Visibility.Collapsed;
            }
            


        }


        private async void ReplayButton_Click(object sender, RoutedEventArgs e) //ReplayButton_Click 
        {

            ViewModel.CorrectAnswers = 0; // Reset correct answers
            ViewModel.TotalAnswered = 0; // Reset total answered
            ViewModel.IsFinished = false; // Reset finished state
            ViewModel.OnPropertyChanged(nameof(ViewModel.ScoreText)); // Update score text

            await ViewModel.LoadQuizAsync(ViewModel.CurrentFileName); // Reload the quiz

            EndScreen.Visibility = Visibility.Collapsed; // Hide end screen

            QuestionTextBlock.Visibility = Visibility.Visible; // Show question text block
            AnswersGrid.Visibility = Visibility.Visible; // Show answers grid
            ScoreTextBlock.Visibility = Visibility.Visible; // Show score text block

        }



        private async void BackButton_Click(Object sender, RoutedEventArgs e)
        {
            MainWindow window = (MainWindow)Application.Current.MainWindow;

            window.MainContent.Content = null;

        }




    }
}
 