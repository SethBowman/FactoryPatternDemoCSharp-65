namespace FactoryPatternDemoCSharp_65;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("What type of phone do you have? (android, apple, or google)");
        var phoneType = Console.ReadLine();
        var phone = PhoneFactory.CreateMobilePhone(phoneType);
        phone.Call();
        phone.Text();
    }
}
