namespace ChallengeTemp
{
    internal class Program
    {
        static void checkFarenheit(int temperature)
        {

            if (temperature > 0 || temperature < 0)
            {
                if (temperature > 0 && temperature <= 10)
                {
                    Console.WriteLine("It's freezing");
                }
                if (temperature >= 11 && temperature <= 20)
                    Console.WriteLine("Very cold weather!");
                if (temperature >= 21 && temperature <= 35)
                    Console.WriteLine("Col weawther");
                if (temperature >= 36 && temperature <= 50)
                    Console.WriteLine("Normal in Weather");
                if (temperature > 51 && temperature <= 65)
                    Console.WriteLine("Its hot");
                if (temperature >= 66 && temperature <= 80)
                    Console.WriteLine("Its very hot");
                else if ((temperature < 0) || (temperature > 80))
                {
                    Console.WriteLine("Temperature not a valid input!");
                }
            }

        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter a temperature in Farenheit ranging from 0-80:");
            int temperature1 = int.Parse(Console.ReadLine());
            checkFarenheit(temperature1);
        }
    }
}
