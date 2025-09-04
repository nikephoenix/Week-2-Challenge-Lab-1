// See https://aka.ms/new-console-template for more information

class TempCheck
{
    static void Main()
    {
        Console.Write("Enter the temperature in Fahrenheit: ");
        int temp = Convert.ToInt32(Console.ReadLine());

        switch (temp)
        {
            case >= 0 and <= 10:
                Console.WriteLine("Freezing weather.");
                break;

            case >= 11 and <= 20:
                Console.WriteLine("Very Cold weather.");
                break;

            case >= 21 and <= 35:
                Console.WriteLine("Cold weather.");
                break;

            case >= 36 and <= 50:
                Console.WriteLine("Normal in Weather.");
                break;

            case >= 51 and <= 65:
                Console.WriteLine("Its Hot.");
                break;

            case >= 66 and <= 80:
                Console.WriteLine("Its Very Hot.");
                break;

            default:
                Console.WriteLine("Temperature out of range.");
                break;
        }
    }
}
