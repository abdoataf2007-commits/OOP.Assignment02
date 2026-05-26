
using static ConsoleApp0.TicketSystem;

namespace ConsoleApp0;

public class TicketSystem
{
    public enum TicketType
    {
        Standerd=0,
        VIP=1,
        IMAX=2
    };
    public struct SeatLocation
    {
        public char Row {  get; set; }
        public int Number { get; set; }
        
        public SeatLocation(char row, int number)
        {

            Row = row;
            Number=number;
        }
        public override string ToString()
        {
            return $"{Row}{Number}";
        }
    }

    public class Ticket
    {
        private string movieName;
        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    movieName = value;
                }

            }
        }


        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }

        private double price;
        public double Price
        {
            get { return price; }
            set
            {
                if (value>0)
                {

                    price = value;
                }
            }
        }
        public double PriceAfterTax
        {
            get {
                
                return price +(price *14 ); 
            }
        }

        private static int ticketCounter = 0;

        public int TicketId { get; }

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

      
        public Ticket(string movieName)
            : this(movieName,TicketType.Standerd , new SeatLocation('A', 1), 50.0)
        {
        }
        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * (taxPercent / 100.0));
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;    
                discountAmount = 0;           
            }
        }
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
        public void PrintTicket()
        {
            Console.WriteLine($"Ticket ID : {TicketId}");
            Console.WriteLine($"Movie     : {MovieName}");
            Console.WriteLine($"Type      : {Type}");
            Console.WriteLine($"Seat      : {Seat}");
            Console.WriteLine($"Price     : {Price:F2}");
            Console.WriteLine($"After Tax : {PriceAfterTax:F2}");
        }
    }     

}

