// Basit bir aritmetik dilin ifadeleri ağaç biçiminde yorumlanır.
IExpression expression = new Add(new Number(5), new Multiply(new Number(2), new Number(3)));
if (expression.Interpret() != 11) throw new Exception("Yorumlama hatası");
Console.WriteLine("Interpreter: OK");

interface IExpression { int Interpret(); }
sealed class Number(int value) : IExpression { public int Interpret() => value; }
sealed class Add(IExpression left, IExpression right) : IExpression
{
    public int Interpret() => checked(left.Interpret() + right.Interpret());
}
sealed class Multiply(IExpression left, IExpression right) : IExpression
{
    public int Interpret() => checked(left.Interpret() * right.Interpret());
}
