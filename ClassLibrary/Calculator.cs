using System;

namespace ClassLibrary
{
    public enum Operation
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Power,
        Sqrt,
        Percent,
        Log10,
        Sin,
        Ctg
    }

    public sealed class HistoryItem
    {
        public DateTime Timestamp { get; }
        public Operation Operation { get; }
        public string Input { get; }
        public string Output { get; }

        public HistoryItem(Operation operation, string input, string output)
        {
            Timestamp = DateTime.Now;
            Operation = operation;
            Input = input;
            Output = output;
        }

        public override string ToString() => $"{Timestamp:HH:mm:ss} | {Operation} | {Input} = {Output}";
    }

    public static class InputValidator
    {
        public static bool TryParseNumber(string text, out double value)
            => double.TryParse(text, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out value);

        public static bool IsValidDivisor(double b) => b != 0.0;

        public static bool IsValidSqrtInput(double x) => x >= 0.0;

        public static bool IsValidLogInput(double x) => x > 0.0;

        // В данной лабораторной считаем корректным диапазон процента [0..100]
        public static bool IsValidPercent(double p) => p >= 0.0 && p <= 100.0;

        // ctg(x) определена при sin(x) != 0 (то есть x не кратно pi)
        public static bool IsValidCtgInput(double x)
        {
            var s = Math.Sin(x);
            return Math.Abs(s) > 1e-12;
        }
    }

    public static class Calculator
    {
        public static double Add(double a, double b) => a + b;
        public static double Sub(double a, double b) => a - b;
        public static double Mul(double a, double b) => a * b;
        public static double Div(double a, double b) => a / b;
        public static double Pow(double a, double b) => Math.Pow(a, b);
        public static double Sqrt(double x) => Math.Sqrt(x);
        public static double Percent(double a, double p) => (a * p) / 100.0;
        public static double Log10(double x) => Math.Log10(x);
        public static double Sin(double x) => Math.Sin(x);
        public static double Ctg(double x) => 1.0 / Math.Tan(x);

        /// <summary>
        /// Унифицированный метод вычисления с проверкой корректности области определения (валидные данные).
        /// Негативное тестирование (ошибочные входы) не требуется, но метод умеет бросать исключения.
        /// </summary>
        public static double Calculate(Operation op, double a, double b = 0)
        {
            return op switch
            {
                Operation.Add => Add(a, b),
                Operation.Subtract => Sub(a, b),
                Operation.Multiply => Mul(a, b),
                Operation.Divide => InputValidator.IsValidDivisor(b) ? Div(a, b) : throw new DivideByZeroException(),
                Operation.Power => Pow(a, b),
                Operation.Sqrt => InputValidator.IsValidSqrtInput(a) ? Sqrt(a) : throw new ArgumentOutOfRangeException(nameof(a)),
                Operation.Percent => InputValidator.IsValidPercent(b) ? Percent(a, b) : throw new ArgumentOutOfRangeException(nameof(b)),
                Operation.Log10 => InputValidator.IsValidLogInput(a) ? Log10(a) : throw new ArgumentOutOfRangeException(nameof(a)),
                Operation.Sin => Sin(a),
                Operation.Ctg => InputValidator.IsValidCtgInput(a) ? Ctg(a) : throw new ArgumentOutOfRangeException(nameof(a)),
                _ => throw new NotSupportedException()
            };
        }
    }
}
