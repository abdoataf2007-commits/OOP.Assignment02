

namespace ConsoleApp0;

public class Cinema
{
   private TicketSystem .Ticket[] tickets =new TicketSystem .Ticket[20];

    public bool AddTicket(TicketSystem.Ticket t)
    {
       
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
               
                tickets[i] = t;

               
                return true;
            }
        }

    
        return false;
    }
    public TicketSystem.Ticket this[int index]
    {
        get
        {
       
            if (index >= 0 && index < tickets.Length)
            {
                return tickets[index];
            }

            return null;
        }

        set
        {
          
            if (index >= 0 && index < tickets.Length)
            {
                tickets[index] = value;
            }
        }
    }
    public TicketSystem.Ticket GetMovieByName(string movieName)
    {
        foreach (TicketSystem.Ticket t in tickets)
        {
            if (t != null && t.MovieName == movieName)
            {
                return t;
            }
        }

        return null;
    }
}

