using System;

namespace oop_ass03
{
    public class Cinema
    {
        public string CinemaName { get; set; }

        
        private readonly Projector _projector = new Projector();

        private Ticket[] tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
        }

      
        public Ticket this[int index]
        {
            get
            {
                if (!IsIndexValid(index))
                    return null;

                return tickets[index];
            }
            set
            {
                if (IsIndexValid(index))
                    tickets[index] = value;
            }
        }

        
        public Ticket this[string keyword]
        {
            get
            {
                foreach (Ticket ticket in tickets)
                {
                    if (ticket != null &&
                        ticket.MovieName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        return ticket;
                    }
                }

                return null;
            }
        }

        
        public bool AddTicket(Ticket ticket)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = ticket;
                    return true;
                }
            }

            return false;
        }

        
        public void PrintAllTickets()
        {
            Console.WriteLine();
            Console.WriteLine("========== All Tickets ==========");

            foreach (Ticket ticket in tickets)
            {
                if (ticket != null)
                {
                    Console.WriteLine(ticket);
                }
            }
        }

        
        public void OpenCinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            _projector.Start();
        }

        
        public void CloseCinema()
        {
            _projector.Stop();
            Console.WriteLine("========== Cinema Closed ==========");
        }

        
        private bool IsIndexValid(int index)
        {
            return index >= 0 && index < tickets.Length;
        }
    }
}