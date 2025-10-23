namespace FactoryPatternDemoCSharp_65;

public class GooglePhone : IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Calling with a Google Phone..");
    }

    public void Text()
    {
        Console.WriteLine("Texting with a Google Phone..");
    }
}