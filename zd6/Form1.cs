using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace zd6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCountDuplicates_Click(object sender, EventArgs e)
        {
            // считываем 10 чисел из TextBox
            string input = textBoxInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Пожалуйста, введите числа.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int[] numbers;
            try
            {
                numbers = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                               .Select(int.Parse)
                               .ToArray();

            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные целые числа, разделенные пробелами.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (numbers.Length == 0)
            {
                MessageBox.Show("Вы не ввели ни одного числа.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<int> countedNumbers = new List<int>();

            listBoxResults.Items.Clear(); // очищаем список перед новым выводом

            for (int i = 0; i < numbers.Length; i++)
            {
                // проверяем, было ли это число уже посчитано
                if (!countedNumbers.Contains(numbers[i]))
                {
                    int count = 0;
                    for (int j = 0; j < numbers.Length; j++)
                    {
                        if (numbers[i] == numbers[j])
                        {
                            count++;
                        }
                    }

                    // добавляем текущее число в список посчитанных
                    countedNumbers.Add(numbers[i]);

                    listBoxResults.Items.Add($"Число {numbers[i]} встречается {count} раз(а)");
                }
            }
        }
    }
}