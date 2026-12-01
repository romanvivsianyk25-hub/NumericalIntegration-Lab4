using System;

namespace NumericalIntegration.Wpf.Models
{
    public class RectangleIntegrator : IIntegrator
    {
        public virtual string Name => "Метод середніх прямокутників";

        public virtual double Integrate(Func<double, double> f, double a, double b, int intervals)
        {
            ValidateParameters(f, intervals);
            if (Math.Abs(b - a) < double.Epsilon) return 0.0;

            double h = (b - a) / intervals;
            double sum = 0.0;

            for (int i = 0; i < intervals; i++)
            {
                double mid = a + (i + 0.5) * h;
                sum += f(mid);
            }

            return sum * h;
        }

        protected static void ValidateParameters(Func<double, double> f, int intervals)
        {
            if (f == null)
                throw new ArgumentNullException(nameof(f), "Функція не може бути null.");
            if (intervals <= 0)
                throw new ArgumentOutOfRangeException(nameof(intervals), "Кількість інтервалів має бути більшою за 0.");
        }
    }

    public class TrapezoidIntegrator : RectangleIntegrator
    {
        public override string Name => "Метод трапецій";

        public override double Integrate(Func<double, double> f, double a, double b, int intervals)
        {
            ValidateParameters(f, intervals);
            if (Math.Abs(b - a) < double.Epsilon) return 0.0;

            double h = (b - a) / intervals;
            double sum = 0.5 * (f(a) + f(b));

            for (int i = 1; i < intervals; i++)
            {
                sum += f(a + i * h);
            }

            return sum * h;
        }
    }

    public class SimpsonIntegrator : RectangleIntegrator
    {
        public override string Name => "Метод Сімпсона";

        public override double Integrate(Func<double, double> f, double a, double b, int intervals)
        {
            ValidateParameters(f, intervals);
            if (intervals % 2 != 0)
                throw new ArgumentException("Метод Сімпсона вимагає парну кількість інтервалів (n).", nameof(intervals));

            if (Math.Abs(b - a) < double.Epsilon) return 0.0;

            double h = (b - a) / intervals;
            double sum = f(a) + f(b);

            for (int i = 1; i < intervals; i++)
            {
                double x = a + i * h;
                sum += (i % 2 == 0 ? 2.0 : 4.0) * f(x);
            }

            return sum * (h / 3.0);
        }
    }
}