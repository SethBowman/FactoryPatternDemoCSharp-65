namespace FactoryPatternDemoCSharp_65;

public static class PhoneFactory
{
    public static IMobilePhone CreateMobilePhone(string phoneType)
    {
        switch (phoneType.ToLower())
        {
            case "iphone":
            case "apple":
                return new ApplePhone();
            case "adroid":
                return new AndroidPhone();
            case "google":
                return new GooglePhone();
            default:
                return new AndroidPhone();
        }
    }
}