using ArithmeticLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArithmeticLibTst
{
    public class ArithmeticTest
    {
        private readonly Arithmetic _arith = new Arithmetic();

        [Fact]
        public void SumOfTwoNumbers_ReturnsCorrectSum()
        {
            Assert.Equal(7, _arith.SumOfTwoNumbers(3, 4));
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ReturnsCorrectDifference()
        {
            Assert.Equal(2, _arith.DifferenceOfTwoNumbers(5, 3));
        }

        [Fact]
        public void ProductOfTwoNumbers_ReturnsCorrectProduct()
        {
            Assert.Equal(12, _arith.ProductOfTwoNumbers(3, 4));
        }

        [Fact]
        public void DivisionOfTwoNumbers_ReturnsQuotient()
        {
            Assert.Equal(2, _arith.DivisionOfTwoNumbers(8, 4));
        }

        [Fact]
        public void DivisionOfTwoNumbers_ByZero_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => _arith.DivisionOfTwoNumbers(5, 0));
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(-3, 3, 0)]
        [InlineData(-5, -2, -7)]
        public void Sum_VariousInputs_Works(int a, int b, int expected)
        {
            Assert.Equal(expected, _arith.SumOfTwoNumbers(a, b));
        }
    }
}
