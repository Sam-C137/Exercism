public static class SimpleCalculator
{
    public static string Calculate(int operand1, int operand2, string? operation)
    {
        try
        {
            return operation switch
            {
                null => throw new ArgumentNullException(nameof(operation)),
                "" => throw new ArgumentException("Operation cannot be empty"),
                "*" => $"{operand1} * {operand2} = {Mul(operand1, operand2)}",
                "+" => $"{operand1} + {operand2} = {Add(operand1, operand2)}",
                "/" => $"{operand1} / {operand2} = {Div(operand1, operand2)}",
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };
        }
        catch (DivideByZeroException e)
        {
            return e.Message;       
        }
    }

    private static int Add(params int[] nums) => nums.Sum();

    private static int Mul(params int[] nums) => nums.Aggregate(1, (acc, x) => acc * x);
    
    private static int Div(int numerator, int denominator)
    {
        return denominator is 0 ? throw new DivideByZeroException("Division by zero is not allowed.") 
            : (numerator / denominator);
    }
}
