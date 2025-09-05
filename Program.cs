namespace Topic_2___Numbers_and_Math
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 1

            Console.WriteLine("I will now count my chickens : ");
            Console.WriteLine("Hens " + (10 + 5 * 2));
            Console.WriteLine("Roosters " + (25 + 30 / 6));

            Console.WriteLine("");

            Console.WriteLine("six" + 6);
            Console.WriteLine("6 + 6");
            Console.WriteLine("6" + 6);
            Console.WriteLine(6 + 6);

            Console.WriteLine("");

            //Part 2

            Console.WriteLine("Now I will count the eggs : ");
            Console.WriteLine(11.0 / 2);

            Console.WriteLine("");

            //Part 3

            Console.WriteLine("Is it true that 3 + 2 < 5 - 7?");

            Console.WriteLine(3 + 2 < 5 - 7);

            Console.WriteLine("What is 3 + 2? " + (3 + 2));
            Console.WriteLine("What is 5 - 7? " + (5 - 7));

            Console.WriteLine("Oh, that's why it's " + (3 + 2 < 5 - 7));

            Console.WriteLine("");

            //Programming Tasks

            Console.WriteLine((21.0 * 8).ToString("C"));

            Console.WriteLine((6.0 / 12).ToString("C"));

            Console.WriteLine((79.99 * 0.13).ToString("C"));

            Console.WriteLine(((5 * 12) + 6) * 2.54);
        }
    }
}
