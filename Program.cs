using static ConsoleApp0.TicketSystem;

namespace ConsoleApp0;

internal class Program
{
    static void Main(string[] args)
    {
        Cinema cinema = new Cinema();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\n===== Enter Ticket {i + 1} =====");



          
            Console.Write("Enter Movie Name: ");
            string movieName = Console.ReadLine();



            
            Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            int typeInput = int.Parse(Console.ReadLine());

            TicketType ticketType = (TicketType)typeInput;



        
            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine().ToUpper());



      
            Console.Write("Enter Seat Number: ");
            int seatNumber = int.Parse(Console.ReadLine());



           
            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());



      
            SeatLocation selectedSeat =
                new SeatLocation(row, seatNumber);



            
            Ticket userTicket =
                new Ticket(movieName, ticketType, selectedSeat, price);



     
            cinema.AddTicket(userTicket);
        }



        Console.WriteLine("\n===== ALL TICKETS =====");

        for (int i = 0; i < 3; i++)
        {
            if (cinema[i] != null)
            {
                cinema[i].PrintTicket();

                Console.WriteLine("-------------------");
            }
        }



     
        Console.Write("\nSearch Movie Name: ");
        string searchName = Console.ReadLine();



        Ticket foundTicket =
            cinema.GetMovieByName(searchName);



        if (foundTicket != null)
        {
            Console.WriteLine("\nMovie Found!");

            foundTicket.PrintTicket();
        }
        else
        {
            Console.WriteLine("\nMovie Not Found!");
        }



      
        Console.WriteLine(
            $"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}"
        );



        Console.ReadLine();
    }
}
