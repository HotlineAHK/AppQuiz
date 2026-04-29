namespace AppQuiz
{
    partial class QuizApp
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            QuizNameLabel = new Label();
            QuestionBox = new GroupBox();
            buttonResult = new Button();
            buttonNext = new Button();
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            labelQuestion = new Label();
            progressBar = new ProgressBar();
            panel1.SuspendLayout();
            QuestionBox.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.Controls.Add(QuizNameLabel);
            panel1.Controls.Add(QuestionBox);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(40);
            panel1.Size = new Size(384, 561);
            panel1.TabIndex = 0;
            // 
            // QuizNameLabel
            // 
            QuizNameLabel.AutoSize = true;
            QuizNameLabel.Location = new Point(40, 22);
            QuizNameLabel.Name = "QuizNameLabel";
            QuizNameLabel.Size = new Size(66, 15);
            QuizNameLabel.TabIndex = 1;
            QuizNameLabel.Text = "Викторина";
            QuizNameLabel.Click += label1_Click;
            // 
            // QuestionBox
            // 
            QuestionBox.Controls.Add(buttonResult);
            QuestionBox.Controls.Add(buttonNext);
            QuestionBox.Controls.Add(radioButton4);
            QuestionBox.Controls.Add(radioButton3);
            QuestionBox.Controls.Add(radioButton2);
            QuestionBox.Controls.Add(radioButton1);
            QuestionBox.Controls.Add(labelQuestion);
            QuestionBox.Controls.Add(progressBar);
            QuestionBox.Dock = DockStyle.Fill;
            QuestionBox.Location = new Point(40, 40);
            QuestionBox.Name = "QuestionBox";
            QuestionBox.Padding = new Padding(20);
            QuestionBox.Size = new Size(304, 481);
            QuestionBox.TabIndex = 0;
            QuestionBox.TabStop = false;
            QuestionBox.Text = "*Вопрос*";
            QuestionBox.Enter += QuestionBox1_Enter;
            // 
            // buttonResult
            // 
            buttonResult.Dock = DockStyle.Bottom;
            buttonResult.Location = new Point(20, 378);
            buttonResult.Name = "buttonResult";
            buttonResult.Size = new Size(264, 30);
            buttonResult.TabIndex = 7;
            buttonResult.Text = "Результат";
            buttonResult.UseVisualStyleBackColor = true;
            buttonResult.Click += ButtonResult_Click;
            // 
            // buttonNext
            // 
            buttonNext.Dock = DockStyle.Bottom;
            buttonNext.Location = new Point(20, 408);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(264, 30);
            buttonNext.TabIndex = 6;
            buttonNext.Text = "Далее";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += ButtonNext_Click;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(30, 200);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(94, 19);
            radioButton4.TabIndex = 5;
            radioButton4.TabStop = true;
            radioButton4.Text = "radioButton4";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(30, 170);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(94, 19);
            radioButton3.TabIndex = 4;
            radioButton3.TabStop = true;
            radioButton3.Text = "radioButton3";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(30, 140);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(94, 19);
            radioButton2.TabIndex = 3;
            radioButton2.TabStop = true;
            radioButton2.Text = "radioButton2";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(30, 110);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(94, 19);
            radioButton1.TabIndex = 2;
            radioButton1.TabStop = true;
            radioButton1.Text = "radioButton1";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // labelQuestion
            // 
            labelQuestion.Dock = DockStyle.Top;
            labelQuestion.Location = new Point(20, 36);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(264, 60);
            labelQuestion.TabIndex = 1;
            labelQuestion.Text = "Вопрос?";
            // 
            // progressBar
            // 
            progressBar.Dock = DockStyle.Bottom;
            progressBar.Location = new Point(20, 438);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(264, 23);
            progressBar.TabIndex = 0;
            // 
            // QuizApp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 561);
            Controls.Add(panel1);
            Name = "QuizApp";
            Text = "QuizApp";
            Load += QuizApp_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            QuestionBox.ResumeLayout(false);
            QuestionBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private GroupBox QuestionBox;
        private ProgressBar progressBar;
        private Label QuizNameLabel;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private Button buttonNext;
        private Button buttonResult;
        private Label labelQuestion;
    }
}
