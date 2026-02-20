using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ClassLibrary;

namespace CalculatorUI.Pages
{
    public partial class CalculatorPage : Page
    {
        private readonly Action<string> _setStatus;
        private static readonly List<HistoryItem> _history = new();

        public CalculatorPage(Action<string> setStatus)
        {
            InitializeComponent();
            _setStatus = setStatus;
            OpSelector.SelectedIndex = 0;
        }

        private Operation GetSelectedOperation()
        {
            return OpSelector.SelectedIndex switch
            {
                0 => Operation.Add,
                1 => Operation.Subtract,
                2 => Operation.Multiply,
                3 => Operation.Divide,
                4 => Operation.Power,
                5 => Operation.Sqrt,
                6 => Operation.Percent,
                7 => Operation.Log10,
                8 => Operation.Sin,
                9 => Operation.Ctg,
                _ => Operation.Add
            };
        }

        private void BtnCalc_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            _setStatus("Вычисление...");

            if (!InputValidator.TryParseNumber(InputA.Text, out var a))
            {
                ErrorText.Text = "Ошибка ввода: поле A должно быть числом.";
                _setStatus("Ошибка ввода A");
                return;
            }

            var op = GetSelectedOperation();

            // Для унарных операций B не обязателен
            var needsB = op is Operation.Add or Operation.Subtract or Operation.Multiply or Operation.Divide or Operation.Power or Operation.Percent;

            var b = 0.0;
            if (needsB)
            {
                if (!InputValidator.TryParseNumber(InputB.Text, out b))
                {
                    ErrorText.Text = "Ошибка ввода: поле B должно быть числом для выбранной операции.";
                    _setStatus("Ошибка ввода B");
                    return;
                }
            }

            // Валидация области определения (без негативного тестирования — здесь просто показываем сообщение)
            if (op == Operation.Divide && !InputValidator.IsValidDivisor(b))
            {
                ErrorText.Text = "Недопустимо: деление на 0.";
                _setStatus("Ошибка: деление на 0");
                return;
            }

            if (op == Operation.Sqrt && !InputValidator.IsValidSqrtInput(a))
            {
                ErrorText.Text = "Недопустимо: для √a требуется a ≥ 0.";
                _setStatus("Ошибка: область определения");
                return;
            }

            if (op == Operation.Log10 && !InputValidator.IsValidLogInput(a))
            {
                ErrorText.Text = "Недопустимо: для log10(a) требуется a > 0.";
                _setStatus("Ошибка: область определения");
                return;
            }

            if (op == Operation.Percent && !InputValidator.IsValidPercent(b))
            {
                ErrorText.Text = "Недопустимо: процент p должен быть в диапазоне [0..100].";
                _setStatus("Ошибка: область определения");
                return;
            }

            if (op == Operation.Ctg && !InputValidator.IsValidCtgInput(a))
            {
                ErrorText.Text = "Недопустимо: ctg(a) определена при sin(a) ≠ 0 (a не кратно π).";
                _setStatus("Ошибка: область определения");
                return;
            }

            try
            {
                var result = Calculator.Calculate(op, a, b);
                Output.Text = result.ToString("G17", System.Globalization.CultureInfo.InvariantCulture);

                var input = needsB ? $"a={a}; b={b}" : $"a={a}";
                _history.Add(new HistoryItem(op, input, Output.Text));

                _setStatus("Готово");
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка вычисления: " + ex.Message;
                _setStatus("Ошибка вычисления");
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            InputA.Text = "";
            InputB.Text = "";
            Output.Text = "";
            ErrorText.Text = "";
            OpSelector.SelectedIndex = 0;
            _setStatus("Очищено");
        }

        public static IReadOnlyList<HistoryItem> GetHistory() => _history.AsReadOnly();
    }
}