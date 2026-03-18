using System;

namespace Lab_rab2_Shumihin_A.U_BPIz_23_02
{
    /// <summary>
    /// Класс для вычисления выражения варианта 4:
    /// Z = Σ(i=1..N) Σ(j=1..K) ((sin(x) * x^i + f^j * y^j) / (i * j))
    /// </summary>
    public class ExpressionCalculator
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double F { get; set; }
        public int N { get; set; }
        public int K { get; set; }

        public ExpressionCalculator()
        {
        }

        public ExpressionCalculator(double x, double y, double f, int n, int k)
        {
            X = x;
            Y = y;
            F = f;
            N = n;
            K = k;
        }

        public bool Validate(out string errorMessage)
        {
            if (N <= 0)
            {
                errorMessage = "Параметр N должен быть больше 0.";
                return false;
            }

            if (K <= 0)
            {
                errorMessage = "Параметр K должен быть больше 0.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public double CalculateVariant4()
        {
            double result = 0.0;

            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= K; j++)
                {
                    double numerator = Math.Sin(X) * Math.Pow(X, i) + Math.Pow(F, j) * Math.Pow(Y, j);
                    double denominator = i * j;

                    result += numerator / denominator;
                }
            }

            return result;
        }
    }
}