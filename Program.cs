namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            //a)Method Overloading:Defining multiple methods with the same name inside the same class
            //a1)Method Overriding:Redefining a method from a base class inside a derived class using the exact same name and signature
            //b)Static Binding:Method calls are resolved at compile time based on the reference type
            //b1)Dynamic Binding:Method calls are resolved at runtime based on the actual object type in memory
            #endregion

            #region Q2

            //a)It prevents any other class from inheriting from it
            //b)Sealed Class: Prevents the entire class from being inherited by any other class
            //b1)Sealed Method: Used only on an overridden methodin a derived class
            //c)No. The sealed keyword explicitly tells the compiler that this is the final allowed implementation of the method
            #endregion


            #region Practical 
            Driver driver = new Driver(1, "Ahmed Mohamed", "01551009750");
            DeliveryCenter center = new DeliveryCenter("Cairo Main Center");
            center.Driver = driver;

            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, "10 Tahrir St", "Cairo");
            ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30, "20 Nile St", "Giza");
            InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100, "5 Main Rd", "Berlin");

            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            center.PrintAllShipments();

            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(s1);
            DeliveryHelper.PrintShipmentDetails(s2);
            DeliveryHelper.PrintShipmentDetails(s3);

            Console.WriteLine("Updating Weight.");
            Console.WriteLine($"Original Weight: {s1.Weight} KG");
            s1.UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {s1.Weight} KG");
            s1.UpdateWeight(5, 0.5);
            Console.WriteLine($"Updated Weight After Packing: {s1.Weight} KG\n");

            Console.WriteLine("Printing Using Shipment []");
            Shipment[] shipments = { s1, s2, s3 };
            foreach (Shipment s in shipments)
            {
                s.PrintShipment();
            }

            CompletedShipment completed = new CompletedShipment("SH004", "Books", 1, 50, "12 St", "Cairo", DateTime.Now);

            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Server", 10, 200, "USA", 300, "5th Ave", "NY");
            priority.GenerateCustomsReport();

            #endregion 


        }
    }
}
