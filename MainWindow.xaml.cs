using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace Lab_rab2_Shumihin_A.U_BPIz_23_02
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FillComboBoxes();
            SetDefaultValues();
        }

        /// <summary>
        /// Заполнение ComboBox в файле логики.
        /// </summary>
        private void FillComboBoxes()
        {
            for (int i = 1; i <= 10; i++)
            {
                CmbN.Items.Add(i);
                CmbK.Items.Add(i);
            }
        }

        /// <summary>
        /// Начальные значения для удобства проверки.
        /// </summary>
        private void SetDefaultValues()
        {
            TxtX.Text = "1,2";
            TxtY.Text = "2";
            TxtF.Text = "1,5";

            CmbN.SelectedIndex = 2;
            CmbK.SelectedIndex = 2;

            TxtA1.Text = "0";
            TxtB1.Text = "0";
            TxtM2.Text = "0";
            TxtN2.Text = "0";
            TxtP3.Text = "0";
            TxtQ3.Text = "0";
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (RbFormula4.IsChecked == true)
                {
                    CalculateVariant4();
                    return;
                }

                if (RbFormula1.IsChecked == true)
                {
                    double a = ParseDouble(TxtA1.Text);
                    double b = ParseDouble(TxtB1.Text);
                    double result = a + b;

                    TxtResult.Text = result.ToString("F6");
                    Title = $"Результат: {result:F6}";
                    return;
                }

                if (RbFormula2.IsChecked == true)
                {
                    double m = ParseDouble(TxtM2.Text);
                    double n = ParseDouble(TxtN2.Text);
                    double result = m * n;

                    TxtResult.Text = result.ToString("F6");
                    Title = $"Результат: {result:F6}";
                    return;
                }

                if (RbFormula3.IsChecked == true)
                {
                    double p = ParseDouble(TxtP3.Text);
                    double q = ParseDouble(TxtQ3.Text);

                    if (Math.Abs(q) < 1e-12)
                    {
                        MessageBox.Show("Для формулы 3 параметр q не должен быть равен 0.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    double result = p / q;

                    TxtResult.Text = result.ToString("F6");
                    Title = $"Результат: {result:F6}";
                    return;
                }

                MessageBox.Show("Выберите формулу.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода чисел.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка вычисления: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Вычисление выражения варианта 4.
        /// </summary>
        private void CalculateVariant4()
        {
            if (string.IsNullOrWhiteSpace(TxtX.Text) ||
                string.IsNullOrWhiteSpace(TxtY.Text) ||
                string.IsNullOrWhiteSpace(TxtF.Text))
            {
                MessageBox.Show("Заполните поля x, y и f.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbN.SelectedItem == null || CmbK.SelectedItem == null)
            {
                MessageBox.Show("Выберите значения N и K.",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double x = ParseDouble(TxtX.Text);
            double y = ParseDouble(TxtY.Text);
            double f = ParseDouble(TxtF.Text);
            int n = (int)CmbN.SelectedItem;
            int k = (int)CmbK.SelectedItem;

            ExpressionCalculator calculator = new ExpressionCalculator(x, y, f, n, k);

            if (!calculator.Validate(out string errorMessage))
            {
                MessageBox.Show(errorMessage,
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double result = calculator.CalculateVariant4();

            TxtResult.Text = result.ToString("F6");
            Title = $"Вариант 4. Результат: {result:F6}";
        }

        /// <summary>
        /// Разбор числа с поддержкой точки и запятой.
        /// </summary>
        private double ParseDouble(string text)
        {
            string normalized = text.Replace('.', ',');

            if (!double.TryParse(
                    normalized,
                    NumberStyles.Float,
                    CultureInfo.GetCultureInfo("ru-RU"),
                    out double value))
            {
                throw new FormatException();
            }

            return value;
        }

        /// <summary>
        /// Валидация для вещественных чисел.
        /// Разрешены цифры, минус, запятая и точка.
        /// </summary>
        private void DoubleTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            char ch = e.Text[0];

            if (!char.IsDigit(ch) && ch != '-' && ch != ',' && ch != '.')
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Запрещаем пробел.
        /// </summary>
        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }
    }
}