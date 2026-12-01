using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NumericalIntegration.Wpf.Models;

namespace NumericalIntegration.Wpf.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private MathFunctionOption _selectedFunction;
        private IIntegrator _selectedIntegrator;
        private string _lowerBoundText = "0";
        private string _upperBoundText = "3.141592653589793";
        private string _intervalsText = "20";
        private string _statusMessage = "Готово до обчислень.";
        private PointCollection _errorGraphPoints = new();
        private string _graphSummary = string.Empty;

        public ObservableCollection<MathFunctionOption> Functions { get; }
        public ObservableCollection<IIntegrator> Integrators { get; }
        public ObservableCollection<IntegrationResultItem> Results { get; } = new();

        public MathFunctionOption SelectedFunction
        {
            get => _selectedFunction;
            set
            {
                if (_selectedFunction != value && value != null)
                {
                    _selectedFunction = value;
                    LowerBoundText = value.DefaultA.ToString(CultureInfo.InvariantCulture);
                    UpperBoundText = value.DefaultB.ToString(CultureInfo.InvariantCulture);
                    OnPropertyChanged();
                }
            }
        }

        public IIntegrator SelectedIntegrator
        {
            get => _selectedIntegrator;
            set
            {
                if (_selectedIntegrator != value && value != null)
                {
                    _selectedIntegrator = value;
                    OnPropertyChanged();
                    UpdateConvergenceGraph();
                }
            }
        }

        public string LowerBoundText
        {
            get => _lowerBoundText;
            set { _lowerBoundText = value; OnPropertyChanged(); }
        }

        public string UpperBoundText
        {
            get => _upperBoundText;
            set { _upperBoundText = value; OnPropertyChanged(); }
        }

        public string IntervalsText
        {
            get => _intervalsText;
            set { _intervalsText = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public PointCollection ErrorGraphPoints
        {
            get => _errorGraphPoints;
            set { _errorGraphPoints = value; OnPropertyChanged(); }
        }

        public string GraphSummary
        {
            get => _graphSummary;
            set { _graphSummary = value; OnPropertyChanged(); }
        }

        public ICommand CalculateCommand { get; }

        public MainViewModel()
        {
            Functions = new ObservableCollection<MathFunctionOption>
            {
                new MathFunctionOption
                {
                    DisplayName = "f(x) = sin(x)   [F(x) = -cos(x)]",
                    Function = Math.Sin,
                    Antiderivative = x => -Math.Cos(x),
                    DefaultA = 0,
                    DefaultB = Math.PI
                },
                new MathFunctionOption
                {
                    DisplayName = "f(x) = x   [F(x) = x² / 2]",
                    Function = x => x,
                    Antiderivative = x => 0.5 * x * x,
                    DefaultA = 0,
                    DefaultB = 1
                },
                new MathFunctionOption
                {
                    DisplayName = "f(x) = x²   [F(x) = x³ / 3]",
                    Function = x => x * x,
                    Antiderivative = x => (x * x * x) / 3.0,
                    DefaultA = 0,
                    DefaultB = 3
                },
                new MathFunctionOption
                {
                    DisplayName = "f(x) = eˣ   [F(x) = eˣ]",
                    Function = Math.Exp,
                    Antiderivative = Math.Exp,
                    DefaultA = 0,
                    DefaultB = 1
                }
            };

            Integrators = new ObservableCollection<IIntegrator>
            {
                new RectangleIntegrator(),
                new TrapezoidIntegrator(),
                new SimpsonIntegrator()
            };

            _selectedFunction = Functions[0];
            _selectedIntegrator = Integrators[2];

            CalculateCommand = new RelayCommand(_ => ExecuteCalculation());
            ExecuteCalculation();
        }

        private bool TryParseInputs(out double a, out double b, out int n, out string error)
        {
            a = b = 0;
            n = 0;
            error = string.Empty;

            if (!double.TryParse(LowerBoundText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out a))
            {
                error = "Некоректне значення нижньої межі a.";
                return false;
            }
            if (!double.TryParse(UpperBoundText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out b))
            {
                error = "Некоректне значення верхньої межі b.";
                return false;
            }
            if (!int.TryParse(IntervalsText, out n) || n <= 0)
            {
                error = "Кількість інтервалів n має бути цілим додатним числом.";
                return false;
            }
            return true;
        }

        private void ExecuteCalculation()
        {
            if (!TryParseInputs(out double a, out double b, out int n, out string error))
            {
                StatusMessage = $"Помилка вводу: {error}";
                return;
            }

            Results.Clear();
            double exact = SelectedFunction.GetExactIntegral(a, b);

            foreach (IIntegrator integrator in Integrators)
            {
                try
                {
                    double approx = integrator.Integrate(SelectedFunction.Function, a, b, n);
                    double absError = Math.Abs(exact - approx);
                    double relError = Math.Abs(exact) > 1e-15 ? (absError / Math.Abs(exact)) * 100.0 : 0.0;

                    Results.Add(new IntegrationResultItem
                    {
                        MethodName = integrator.Name,
                        Intervals = n,
                        CalculatedValue = approx,
                        ExactValue = exact,
                        AbsoluteError = absError,
                        RelativeErrorPercent = relError,
                        Note = a > b ? "Межі a > b (знак змінено автоматично)" : "Успішно"
                    });
                }
                catch (Exception ex)
                {
                    Results.Add(new IntegrationResultItem
                    {
                        MethodName = integrator.Name,
                        Intervals = n,
                        CalculatedValue = double.NaN,
                        ExactValue = exact,
                        AbsoluteError = double.NaN,
                        RelativeErrorPercent = double.NaN,
                        Note = ex.Message
                    });
                }
            }

            StatusMessage = $"Розрахунок завершено для [{a:G4}; {b:G4}], n = {n}. Еталон = {exact:F8}.";
            UpdateConvergenceGraph();
        }

        private void UpdateConvergenceGraph()
        {
            if (!TryParseInputs(out double a, out double b, out _, out _))
                return;

            int[] steps = { 10, 20, 40, 80, 160 };
            double exact = SelectedFunction.GetExactIntegral(a, b);
            var errors = new List<(int n, double err)>();

            foreach (int step in steps)
            {
                try
                {
                    double val = SelectedIntegrator.Integrate(SelectedFunction.Function, a, b, step);
                    errors.Add((step, Math.Abs(exact - val)));
                }
                catch
                {
                }
            }

            if (errors.Count == 0) return;

            double width = 440.0;
            double height = 140.0;
            double marginX = 20.0;
            double marginY = 15.0;

            double maxErr = errors.Max(e => e.err);
            if (maxErr < 1e-16) maxErr = 1e-16;

            var points = new PointCollection();
            for (int i = 0; i < errors.Count; i++)
            {
                double x = marginX + (i / (double)(errors.Count - 1)) * width;
                double normalizedY = errors[i].err / maxErr;
                double y = (marginY + height) - (normalizedY * height);
                points.Add(new Point(x, y));
            }

            ErrorGraphPoints = points;
            GraphSummary = $"Стратегія: {SelectedIntegrator.Name} | " +
                           string.Join(" → ", errors.Select(e => $"n={e.n}: {e.err:E2}"));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}