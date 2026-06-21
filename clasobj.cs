class Padai
{
    public string Subject = "";
    public int Section;

    public void Introduce()
    {
        Console.WriteLine("Hello, my sub is " + Subject);
        Console.WriteLine("My section is " + Section);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Padai p1 = new Padai();

        p1.Subject = "C#";
        p1.Section = 1;

        p1.Introduce();
    }
}