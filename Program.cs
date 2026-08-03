class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
        // cars[0] = "Opel";
        // for(int i = 0; i<cars.Length; i++)
        // {
        //     Console.WriteLine(cars[i]);
        // }
        // FIsrt Task: Print the first and last car in the array
        Console.WriteLine($"First Car: {cars[0]}");
        Console.WriteLine($"Last Car: {cars[3]}");
        // sencons task to replace ford with tesla and print the array
        cars[2] = "Tesla";

        Console.WriteLine("Updated Car List:");
        for (int i = 0; i < cars.Length; i++)
        {
            Console.WriteLine(cars[i]);
        }
        //enter index of the car to be printed
        Console.WriteLine("Enter the index of the car to be printed (0-3):");
        int index = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i <= index; i++)
        {
            if (index >= 0 && index < cars.Length)
            {
                Console.WriteLine($"Car at index {index}: {cars[index]}");
                break;
            }
            else
            {
                Console.WriteLine("Invalid index. Please enter a number between 0 and 3.");
                index = Convert.ToInt32(Console.ReadLine());
            }
        }
        //for each loop to print the array
        string[] cities = { "Islamabad", "Lahore", "Karachi", "Peshawar" };
        foreach (string city in cities)
        {
            Console.WriteLine($"City:  {city}");
        }
        // Print every marks of the student using foreach loop
        int[] marks = { 85, 72, 91, 64, 88 };
        int totalmarks = 0;

        foreach (int mark in marks)
        {
            totalmarks += mark;
            Console.WriteLine($"Mark: {mark}");
        }
        Console.WriteLine($"Total Marks: {totalmarks}");
        Console.WriteLine($"Average MArks : {totalmarks / marks.Length}");

    }
}