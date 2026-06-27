using System;
using System.IO;
using System.Windows.Forms;

namespace Lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            buttonCheck.Click += buttonCheck_Click;
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            string subject = GetSubject();
            if (subject == null)
            {
                MessageBox.Show("Оберіть предмет!");
                return;
            }

            int grade = GetGrade();

            string result = GetResult(grade);

            labelResult.Text = $"Предмет: {subject}\nОцінка: {grade}\nВисновок: {result}";

            SaveToFile(subject, grade, result);
        }

        private string GetSubject()
        {
            if (radioButton1.Checked)
                return "Математика";

            if (radioButton2.Checked)
                return "Фізика";

            if (radioButton3.Checked)
                return "Програмування";

            return null;
        }

        private int GetGrade()
        {
            if (checkBoxFile.Checked)
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "grade.txt");

                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл grade.txt не знайдено!");
                    return 0;
                }

                string text = File.ReadAllText(path);
                int.TryParse(text, out int gradeFromFile);
                return gradeFromFile;
            }
            else
            {
                int.TryParse(textBoxGrade.Text, out int gradeFromInput);
                return gradeFromInput;
            }
        }

        private string GetResult(int grade)
        {
            if (grade >= 90 && grade <= 100)
                return "Відмінно";

            if (grade >= 75 && grade <= 89)
                return "Добре";

            if (grade >= 60 && grade <= 74)
                return "Задовільно";

            return "Незадовільно";
        }

        private void SaveToFile(string subject, int grade, string result)
        {
            string path = "result.txt";

            string line =
                $"Предмет: {subject} | Оцінка: {grade} | Результат: {result}{Environment.NewLine}";

            File.AppendAllText(path, line);
        }
    }
}