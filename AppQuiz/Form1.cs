namespace AppQuiz
{
    public partial class QuizApp : Form
    {
        private List<Question> questions = new();
        private int currentQuestionIndex = 0;
        private int correctAnswers = 0;
        private RadioButton[] radioButtons;

        public QuizApp()
        {
            InitializeComponent();
            radioButtons = new[] { radioButton1, radioButton2, radioButton3, radioButton4 };
            LoadQuestions();
            DisplayQuestion();
        }

        private void LoadQuestions()
        {
            string? filePath = new[] 
            { 
                "questions.txt",
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "questions.txt"),
                Path.Combine(Directory.GetCurrentDirectory(), "questions.txt")
            }.FirstOrDefault(File.Exists);

            if (filePath == null)
            {
                MessageBox.Show("Файл questions.txt не найден!");
                return;
            }

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split('|');
                if (parts.Length < 6)
                    continue;

                questions.Add(new Question
                {
                    Text = parts[0],
                    Answers = parts[1..5],
                    CorrectAnswerIndex = int.Parse(parts[5]) - 1
                });
            }

            progressBar.Maximum = questions.Count;
        }

        private void DisplayQuestion()
        {
            if (currentQuestionIndex >= questions.Count)
                return;

            var question = questions[currentQuestionIndex];
            labelQuestion.Text = question.Text;

            for (int i = 0; i < radioButtons.Length; i++)
            {
                radioButtons[i].Text = question.Answers[i];
                radioButtons[i].Checked = false;
            }

            progressBar.Value = currentQuestionIndex + 1;
            QuestionBox.Text = $"Вопрос {currentQuestionIndex + 1} из {questions.Count}";
            buttonNext.Text = currentQuestionIndex == questions.Count - 1 ? "Финиш" : "Далее";
        }

        private int GetSelectedAnswer()
        {
            for (int i = 0; i < radioButtons.Length; i++)
                if (radioButtons[i].Checked)
                    return i;
            return -1;
        }

        private void ButtonNext_Click(object sender, EventArgs e)
        {
            int selectedAnswer = GetSelectedAnswer();
            if (selectedAnswer == -1)
            {
                MessageBox.Show("Выберите ответ!");
                return;
            }

            if (selectedAnswer == questions[currentQuestionIndex].CorrectAnswerIndex)
                correctAnswers++;

            currentQuestionIndex++;

            if (currentQuestionIndex >= questions.Count)
                ShowResults();
            else
                DisplayQuestion();
        }

        private void ButtonResult_Click(object sender, EventArgs e) => ShowResults();

        private void ShowResults()
        {
            string message = $"Викторина завершена!\n\n" +
                           $"Правильных ответов: {correctAnswers} из {questions.Count}\n" +
                           $"Процент: {Math.Round(correctAnswers * 100.0 / questions.Count, 1)}%";

            MessageBox.Show(message, "Результаты");
            ResetQuiz();
        }

        private void ResetQuiz()
        {
            currentQuestionIndex = 0;
            correctAnswers = 0;
            DisplayQuestion();
        }

        private void QuestionBox1_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void QuizApp_Load(object sender, EventArgs e) { }
    }

    public class Question
    {
        public string Text { get; set; } = string.Empty;
        public string[] Answers { get; set; } = Array.Empty<string>();
        public int CorrectAnswerIndex { get; set; }
    }
}
