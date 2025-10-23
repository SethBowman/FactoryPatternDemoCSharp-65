namespace FactoryPatternDemoCSharp_65;

public class AndroidPhone : IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Calling with an Android Phone..");
    }

    public void Text()
    {
        Console.WriteLine("Texting with an Android Phone..");
    }
}