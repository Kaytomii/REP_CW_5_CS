namespace CW_5.MyExceptions;

internal class InvalidAmountException : Exception
{
    public InvalidAmountException(string mes) : base(mes)
    {

    }
}