namespace ArithmeticLib
{
    public class Arithmetic
    {
        public int SumOfTwoNumbers(int num1, int num2) => num1 + num2;

        public int DifferenceOfTwoNumbers(int num1, int num2) => num1 - num2;

        public int ProductOfTwoNumbers(int num1, int num2) => num1 * num2;

        // Integer division; throws DivideByZeroException if num2 == 0
        public int DivisionOfTwoNumbers(int num1, int num2)
        {
            if (num2 == 0)
                throw new DivideByZeroException("Divider cannot be zero.");
            return num1 / num2;
        }
    }
}
