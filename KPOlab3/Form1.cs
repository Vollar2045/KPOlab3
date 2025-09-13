using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace KPOlab3
{
    public struct STUDENT
    {
        public string NAME;
        public string GROUP;
        public int[] SES;
        public double GetAverageScore()
        {
            if (SES == null || SES.Length == 0) return 0;
            return SES.Average();
        }
        public bool HasOnlyGoodGrades()
        {
            if (SES == null) return false;
            foreach (var grade in SES)
            {
                if (grade != 4 && grade != 5)
                {
                    return false;
                }
            }
            return true;
        }
    }
    public partial class Form1 : Form
    {
        private STUDENT[] STUD1 = new STUDENT[10];
        private int studentCount = 0;
        public Form1()
        {
            InitializeComponent();
            UpdateStudentCount();
        }
        private void UpdateStudentCount()
        {
            lblResult.Text = $"Добавлено студентов: {studentCount}/10";
        }
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (studentCount >= STUD1.Length)
            {
                MessageBox.Show("Массив заполнен! Максимальное количество студентов - 10.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите фамилию и инициалы!");
                txtName.Focus();
                return;
            }
            string name = txtName.Text.Trim();
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-')
                {
                    MessageBox.Show("ФИО может содержать только буквы, пробелы, точки и дефисы!");
                    txtName.Focus();
                    txtName.SelectAll();
                    return;
                }
            }
            if (!name.Contains(' '))
            {
                MessageBox.Show("Введите фамилию и инициалы через пробел (например: Иванов И.И.)!");
                txtName.Focus();
                txtName.SelectAll();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtGroup.Text))
            {
                MessageBox.Show("Введите номер группы!");
                return;
            }
            int[] grades = new int[5];
            TextBox[] gradeBoxes = { txtGrade1, txtGrade2, txtGrade3, txtGrade4, txtGrade5 };
            for (int i = 0; i < 5; i++)
            {
                if (!int.TryParse(gradeBoxes[i].Text, out grades[i]) || grades[i] < 1 || grades[i] > 5)
                {
                    MessageBox.Show($"Оценка {i + 1} должна быть целым числом от 1 до 5!");
                    return;
                }
            }
            STUDENT student = new STUDENT
            {
                NAME = txtName.Text.Trim(),
                GROUP = txtGroup.Text.Trim(),
                SES = grades
            };
            STUD1[studentCount] = student;
            studentCount++;
            UpdateStudentCount();
            txtName.Clear();
            txtGroup.Clear();
            foreach (var box in gradeBoxes)
            {
                box.Clear();
            }
            UpdateStudentsList();
            MessageBox.Show("Студент добавлен успешно!");
        }        
        private void btnSortByAverage_Click(object sender, EventArgs e)
        {
            if (studentCount == 0)
            {
                MessageBox.Show("Нет данных для сортировки!");
                return;
            }
            STUDENT[] sortedArray = CopyStudentArray(STUD1, studentCount);
            SortByAverage(sortedArray, studentCount);
            for (int i = 0; i < studentCount; i++)
            {
                STUD1[i] = sortedArray[i];
            }
            UpdateStudentsList();
            MessageBox.Show("Студенты отсортированы по среднему баллу!");
        }
        private STUDENT[] CopyStudentArray(STUDENT[] source, int length)
        {
            STUDENT[] copy = new STUDENT[length];
            for (int i = 0; i < length; i++)
            {
                copy[i] = source[i];
            }
            return copy;
        }
        private void SortByAverage(STUDENT[] array, int length)
        {
            for (int i = 0; i < length - 1; i++)
            {
                for (int j = 0; j < length - i - 1; j++)
                {
                    if (array[j].GetAverageScore() > array[j + 1].GetAverageScore())
                    {
                        STUDENT temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }

        private void btnShowGoodStudents_Click(object sender, EventArgs e)
        {
            lstStudents.Items.Clear();
            bool foundGoodStudents = false;
            for (int i = 0; i < studentCount; i++)
            {
                if (STUD1[i].HasOnlyGoodGrades())
                {
                    if (!foundGoodStudents)
                    {                       
                        lstStudents.Items.Add("=== СТУДЕНТЫ С ОЦЕНКАМИ 4 И 5 ===");
                        lstStudents.Items.Add("");
                        foundGoodStudents = true;
                    }
                    string grades = string.Join(", ", STUD1[i].SES);
                    lstStudents.Items.Add($"{STUD1[i].NAME} - Группа: {STUD1[i].GROUP}");
                    lstStudents.Items.Add($"Оценки: [{grades}] - Средний: {STUD1[i].GetAverageScore():F2}");
                    lstStudents.Items.Add("");
                }
            }
            if (!foundGoodStudents)
            {
                MessageBox.Show("Студентов с оценками только 4 и 5 не найдено!");
            }
        }
        private void UpdateStudentsList()
        {
            lstStudents.Items.Clear();
            if (studentCount == 0)
            {
                lstStudents.Items.Add("Студентов нет");
                return;
            }
            lstStudents.Items.Add("=== ВСЕ СТУДЕНТЫ ===");
            lstStudents.Items.Add("");
            for (int i = 0; i < studentCount; i++)
            {
                string grades = string.Join(", ", STUD1[i].SES);
                lstStudents.Items.Add($"{i + 1}. {STUD1[i].NAME} - Группа: {STUD1[i].GROUP}");
                lstStudents.Items.Add($"   Оценки: [{grades}] - Средний: {STUD1[i].GetAverageScore():F2}");
                lstStudents.Items.Add("");
            }
        }
    }
}