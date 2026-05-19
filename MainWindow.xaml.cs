using System;
using System.Windows;

namespace Lab_rab1_Popova_BPI_23_02
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SalaryTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c) && c != '.' && c != ',')
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void CalculateAgeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DateTime.TryParse(BirthDatePicker.Text, out DateTime birthDate)
                    && birthDate <= DateTime.Today
            && !string.IsNullOrWhiteSpace(LastNameTextBox.Text))
                {
                    var worker = new Worker
                    {
                        LastName = LastNameTextBox.Text,
                        Salary = decimal.Parse(SalaryTextBox.Text),
                        BirthDate = birthDate
                    };

                    int age = worker.CalculateAge();
                    ResultTextBlock.Text = $"Возраст работника {worker.LastName}: {age} лет";
                }
                else
                {
                    ResultTextBlock.Text = "Ошибка: введите корректную дату рождения и фамилию!";
                }
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DaysTo50Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DateTime.TryParse(BirthDatePicker.Text, out DateTime birthDate)
                    && birthDate <= DateTime.Today
                    && !string.IsNullOrWhiteSpace(LastNameTextBox.Text))
                {
                    var worker = new Worker
                    {
                        LastName = LastNameTextBox.Text,
                        Salary = decimal.Parse(SalaryTextBox.Text),
                        BirthDate = birthDate
                    };

                    int days = worker.DaysTo50();
                    if (days == 0)
                        ResultTextBlock.Text = $"{worker.LastName} уже исполнилось 50 лет или больше";
                    else
                        ResultTextBlock.Text = $"До 50-летия {worker.LastName} осталось {days} дней";
                }
                else
                {
                    ResultTextBlock.Text = "Ошибка: введите корректную дату рождения и фамилию!";
                }
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}