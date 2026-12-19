namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region
            /*Question 1
            Answer the following questions:

            a) What is the difference between a class and a struct?
            #####CLASS####
            1- its a Reference Type
            2-Inheritance(Supported)
            3-Constructor Parameterless Provided if not exit
            4-stored in Heap
            5-Null

            #####Value Type####
            1- its a Value Type
            2-Inheritance(Not Supported)
            3-Constructor Parameterless always exit
            4-stored in Stack
            5-Not Null


            b) Why are classes more suitable than structs for large applications?
            ####Because it used in more complex relations and provide Inheritance - Encapsulation - Polymorphism - Sharing same Reference between objects

             */

            #endregion 

            #region
            /*
             
             Question 2
             Consider the following code:

            public class Shipment
            {
                public string TrackingCode { get; set; }
            }

                public class ExpressShipment : Shipment
            {
                public decimal ExtraFee { get; set; }
            }

            a) Which class is the parent class?
            #### Shipment Class ####

            b) Which class is the child class?
            #### ExpressShipment Class ####

            c) What members are inherited by ExpressShipment?
            ####TrackingCode Property Cause it public ####

            d) Why is inheritance better than duplicating the same code in multiple classes?
            ####Maintainance, Code Reusabiliy and reduce duplication code####

             */
            #endregion

            #region

            //Practical Task

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                default);

            //standard.PrintShipment();
            //Console.WriteLine("\n------------------------------"); just for make sure step by step

            ExpressShipment express = new ExpressShipment(
                "SH002", 
                "Mobile Phone", 
                2, 
                60, 
                default, 
                30);
            //express.PrintShipment();
            //Console.WriteLine("\n------------------------------");

            InternationalShipment international = new InternationalShipment(
                 "SH003", 
                 "Television", 
                 8, 
                 120,
                 default, 
                 "Germany", 
                 100
                );
            //international.PrintShipment();
            //Console.WriteLine("\n------------------------------");

            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");

            Console.WriteLine();

            center.PrintAllShipments();

            //Search For Shipment
            Console.WriteLine();

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("Shipment Found Successfully.");
                Console.WriteLine();
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            //Remove Shipment


            Console.WriteLine();

            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool isRemoved = center.RemoveShipment(removeCode);

            if (isRemoved)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            //Print The Remaining
            Console.WriteLine("Remaining Shipments");
            

            for (int i = 0; i < 20; i++)
            {
                if (center[i] == null)
                {
                    break;
                }

                Console.WriteLine();
                Console.WriteLine($"Tracking Code : {center[i].TrackingCode}");
            }

            #endregion


        }
    }
}
