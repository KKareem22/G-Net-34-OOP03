using G_Net_34_OOP03.Part02;

namespace G_Net_34_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Q01
            /*Q1 : Identify the type of relationship in each scenario below (Inheritance, Association, Aggregation, Composition, or Dependency):
             * a) A University has Departments. If the university is closed, the departments no longer exist?
             * answer [a]):Composition
             * b)A Driver uses a Car. The driver does not own the car?
             * answer [b]):I am confused between Dependency and Association, but I will choose Dependency because the question confirmed that the driver uses the car but it is not his.
             * c)A Dog is an Animal.?
             * answer [c]):Inheritance
             * d)A Team has Players. If the team is deleted, the players still exist?
             * answer [d]):Aggregation
             * e)A method receives a Logger as a parameter and calls it inside the method only?
             * answer [e]):Dependency
             */
            #endregion
            #region Q02
            //Answer the following questions about access modifiers and sealed:
            /*
             *a) A parent class has a protected field. Can a child class in a different assembly access it? What about through an object instance from outside? 
             * :Yes because protected members are only accessible within the same assembly or by derived classes , but not through an object instance from outside.
             * b)What is the difference between protected internal and private protected?
             * protected internal = same assembly OR child anywhere (more open). private protected = child in same assembly only (more restrictive).
             * c)What does the sealed keyword do when applied to a class? What about when applied to a method?
             * Sealed class → no one can inherit from it. Sealed method → no one can override it further.
             * d)Can you create an object from a sealed class using new? Why or why not?
             *  Yes! Sealed prevents inheritance, not instantiation. You can still create objects.
             */
            #endregion

            #endregion
            Ticket[] tickets = new Ticket[]
            {
                new StandardTicket("Movie A",100m,"B-2"),
                new VIPTicket("Movie B",100m,true),
                new IMAXTicket("Movie C",100m,false),
            };
            Cinema cinema = new Cinema();
            foreach(var t in tickets)
            {
                cinema.AddTicket(t);
            }
            
            cinema.OpenCinema();
            Console.WriteLine();
            
            cinema.PrintAllTickets();
            Console.WriteLine();
            Console.WriteLine("=======Statistics=======");
            Console.WriteLine($"Total Tickets Created:{Ticket.GetTotalTickets()}");
            Console.WriteLine($"\nBooking Reference 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"\nBooking Reference 2: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine();
            double groupPrice = BookingHelper.CalcGroupDiscount(5, 100);
            Console.WriteLine($"Group Price for 5 tickets at 100 EGP each with discount: {groupPrice}  EGP (10% off applied)");
            Console.WriteLine();
            cinema.CloseCinema();
            Console.ReadLine();
        }
    }
}
