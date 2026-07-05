#region : Q1

// a - composition 
// b - association
// c - inheritance
// d - aggregation 
// e - dependency
#endregion
#region : Q2

//a) A parent class has a protected field. Can a child class in a different assembly access it?
// ans => yes can  
//What about through an object instance from outside?
// =>  no can not accses from class that not inherit from the parent 

//b) What is the difference between protected internal and private protected?
// ans => protected internal : it can access from the child that inhert from the parent "OR" from any class inside the project 
// => private protected : can access only by child class inside the same project 

//c) What does the sealed keyword do when applied to a class? => it mean there are not classes can inherit from this class
//What about when applied to a method? => it mean no class can orride on this method 

//d) Can you create an object from a sealed class using new? Why or why not?
// => yes because "sealed" prevent the inhertince only not creating objects 
#endregion
#region : Part 2


using oop_ass03;

Cinema cinema = new Cinema("Amir");

cinema.OpenCinema();

cinema.AddTicket(new StandardTicket("Inception", 120, "A-5"));
cinema.AddTicket(new VIPTicket("Avengers", 200, true));
cinema.AddTicket(new IMAXTicket("Dune", 180, false));

cinema.PrintAllTickets();

Console.WriteLine();
Console.WriteLine("========== Statistics ==========");
Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

Console.WriteLine();
Console.WriteLine($"Booking Ref 1: {BookingHelper.GenerateBookingReference()}");
Console.WriteLine($"Booking Ref 2: {BookingHelper.GenerateBookingReference()}");

cinema.CloseCinema();
#endregion
