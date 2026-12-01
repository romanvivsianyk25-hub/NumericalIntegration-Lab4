using System;

namespace NumericalIntegration.Wpf.Models
{
    public class MathFunctionOption
    {
        public string DisplayName { get; init; } = string.Empty;
        public Func<double, double> Function { get; init; } = _ => 0;
        public Func<double, double> Antiderivative { get; init; } = _ => 0;
        public double DefaultA { get; init; }
        public double DefaultB { get; init; }

        public double GetExactIntegral(double a, double b) => Antiderivative(b) - Antiderivative(a);
    }

    public class IntegrationResultItem
    {
        public string MethodName { get; init; } = string.Empty;
        public int Intervals { get; init; }
        public double CalculatedValue { get; init; }
        public double ExactValue { get; init; }
        public double AbsoluteError { get; init; }
        public double RelativeErrorPercent { get; init; }
        public string Note { get; init; } = "ОК";
    }
}