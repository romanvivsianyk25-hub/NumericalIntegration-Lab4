using NumericalIntegration.Wpf.Models;
using System;
using Xunit;

namespace NumericalIntegration.Tests
{
    public class IntegratorTests
    {
        [Theory]
        [InlineData(typeof(RectangleIntegrator))]
        [InlineData(typeof(TrapezoidIntegrator))]
        [InlineData(typeof(SimpsonIntegrator))]
        public void Integrate_LinearFunction_ReturnsExactValue(Type integratorType)
        {
            var integrator = (IIntegrator)Activator.CreateInstance(integratorType)!;
            Func<double, double> f = x => 2 * x + 1;

            double result = integrator.Integrate(f, 0, 4, 10);

            Assert.Equal(20.0, result, precision: 6);
        }

        [Fact]
        public void SimpsonIntegrator_SinFromZeroToPi_ReturnsTwoWithHighPrecision()
        {
            IIntegrator simpson = new SimpsonIntegrator();

            double result = simpson.Integrate(Math.Sin, 0, Math.PI, 40);

            Assert.Equal(2.0, result, precision: 5);
        }

        [Fact]
        public void TrapezoidIntegrator_QuadraticFunction_ConvergesWithMoreIntervals()
        {
            IIntegrator trapezoid = new TrapezoidIntegrator();
            Func<double, double> f = x => x * x;

            double error10 = Math.Abs(9.0 - trapezoid.Integrate(f, 0, 3, 10));
            double error100 = Math.Abs(9.0 - trapezoid.Integrate(f, 0, 3, 100));

            Assert.True(error100 < error10);
            Assert.Equal(9.0, trapezoid.Integrate(f, 0, 3, 100), precision: 3);
        }

        [Fact]
        public void SimpsonIntegrator_OddIntervals_ThrowsArgumentException()
        {
            IIntegrator simpson = new SimpsonIntegrator();

            Assert.Throws<ArgumentException>(() => simpson.Integrate(Math.Sin, 0, 1, 5));
        }

        [Fact]
        public void Integrate_ReversedBounds_ReturnsNegativeIntegral()
        {
            IIntegrator rectangle = new RectangleIntegrator();
            Func<double, double> f = x => x;

            double result = rectangle.Integrate(f, 2, 0, 10);

            Assert.Equal(-2.0, result, precision: 6);
        }
    }
}