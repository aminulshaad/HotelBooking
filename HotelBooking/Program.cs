using System;
using System.Collections.Generic;
using System.Linq;
namespace htel
{
    // CHANGE 2: one Booking object holds all the details of one customer
    class Booking
    {
        public string Name { get; set; }
        public int Nights { get; set; }
        public bool RoomService { get; set; }
        public double Cost { get; set; }
        public Booking(string name, int nights, bool roomService, double cost)
        {
            Name = name;
            Nights = nights;
            RoomService = roomService;
            Cost = cost;
        }
    }

    internal class Program
    {
        // Prices are kept in one place so they are easy to change
        const double ShortStayRate = 100.0; // 1 - 3 nights
        const double MediumStayRate = 80.5; // 4 - 10 nights
        const double LongStayRate = 75.3; // 11 - 20 nights
        const double RoomServiceRate = 0.10; // 10% extra

        static void Main(string[] args)
        {
            Console.WriteLine("\t\t\tWelcome to Sydney Hotel Booking System");

        
        
            // CHANGE 3: a List grows as needed, so there is no 20-customer limit
            List<Booking> bookings = new List<Booking>();
            while (true)
            {
                string name = ReadName();
                int nights = ReadNights();
                bool roomService = ReadRoomService();
                double cost = CalculateCost(nights, roomService);
                Booking booking = new Booking(name, nights, roomService, cost);
                bookings.Add(booking);
                Console.WriteLine($"Total price for {booking.Name} is ${booking.Cost:F2}");
                Console.WriteLine("________________________________________");
                Console.WriteLine("Press q to exit or press any other key to continue:");
                string choice = Console.ReadLine() ?? "";
                if (choice.Trim().ToLower() == "q")
                {
                    break;
                }
                Console.WriteLine("________________________________________");
            }
            PrintSummary(bookings);
            PrintHighestAndLowest(bookings);
        }

        // CHANGE 1: the pricing rules are in their own function
        static double CalculateCost(int nights, bool roomService)
        {
            double rate;
            if (nights <= 3)
                rate = ShortStayRate;
            else if (nights <= 10)
                rate = MediumStayRate;
            else
                rate = LongStayRate;
            double cost = nights * rate;
            if (roomService)
            {
                cost = cost + (cost * RoomServiceRate);
            }
            return cost;
        }

        static string ReadName()
        {
            while (true)
            {
                Console.WriteLine("Enter Customer Name:");
                string name = (Console.ReadLine() ?? "").Trim();
                if (name != "")
                    return name;
                Console.WriteLine("Name cannot be empty.");
            }
        }

        static int ReadNights()
        {
            Console.WriteLine("Enter Number of nights (1-20):");
            while (true)
            {
                // TryParse does not crash if the user types letters
                if (int.TryParse(Console.ReadLine(), out int nights)
                    && nights >= 1 && nights <= 20)
                {
                    return nights;
                }
                Console.WriteLine("Invalid input. Nights must be between 1 and 20:");
            }
        }

        static bool ReadRoomService()
        {
            Console.WriteLine("Enter yes/no to indicate whether you want room service:");
            while (true)
            {
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer == "yes" || answer == "y")
                    return true;
                if (answer == "no" || answer == "n")
                    return false;
                Console.WriteLine("Please enter yes or no:");
            }
        }

        static void PrintSummary(List<Booking> bookings)
        {
            Console.WriteLine();
            Console.WriteLine("\t\t\tSummary of Reservations");
            Console.WriteLine(
                $"{"Name",-20}{"Nights",-10}{"Room service",-15}{"Charge",10}");
            foreach (Booking b in bookings)
            {
                string service = b.RoomService ? "yes" : "no";
                string charge = "$" + b.Cost.ToString("F2");
                Console.WriteLine($"{b.Name,-20}{b.Nights,-10}{service,-15}{charge,10}");
            }
Console.WriteLine($"Number of bookings: {bookings.Count}");
        }

        // CHANGE 4: LINQ finds the highest and lowest spender
        static void PrintHighestAndLowest(List<Booking> bookings)
        {
            Booking highest = bookings.OrderByDescending(b => b.Cost).First();
            Booking lowest = bookings.OrderBy(b => b.Cost).First();
            Console.WriteLine(
                $"Customer spending the most is {highest.Name} ${highest.Cost:F2}");
            Console.WriteLine(
                $"Customer spending the least is {lowest.Name} ${lowest.Cost:F2}");
        }
    }
}
