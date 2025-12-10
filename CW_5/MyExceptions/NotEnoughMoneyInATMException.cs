namespace CW_5.MyExceptions;

internal class NotEnoughMoneyInATMException : Exception
{
    public NotEnoughMoneyInATMException(string mes) : base(mes)
    {

    }
}
