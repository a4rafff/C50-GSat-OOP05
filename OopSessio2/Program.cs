using System.Drawing;

namespace OopSessio2
{
    class Program
    {

        static void Main(string[] args)
        {
            #region q1
            //a) What is the difference between a class and a struct?

            // class is a reference type, while a struct is a value type. This means that when you create an instance of a class, it is stored on the heap and accessed through a reference, while an instance of a struct is stored on the stack and contains the actual data.


            // b) Why are classes more suitable than structs for large applications?

            // because class support inheritance and in large applications need to lagre storage and this in heap but stack is limited memory 
            #endregion


            #region Q2

            /*  
              
               
               a) Which class is the parent class?
                parent is Shipment


               b) Which class is the child class?
               child is ExpressShipment
                
                
               c) What members are inherited by ExpressShipment?
                ExtraFee , TracingCode
               
               
               d) Why is inheritance better than duplicating the same code in multiple classes?
               Inheritance is better because it allows us to reuse code from a parent class instead of writing the same code in multiple classes.



            */
            #endregion

            //    #region full example

            //    Console.Write("Enter Center Name: ");
            //    string centerName = Console.ReadLine();

            //    DeliveryCenter center = new DeliveryCenter(centerName);

            //    Console.WriteLine("\nEnter Standard Shipment Details:");

            //    Console.Write("Tracking Code: ");
            //    string trackingCode1 = Console.ReadLine();

            //    Console.Write("Description: ");
            //    string description1 = Console.ReadLine();

            //    Console.Write("Weight: ");
            //    double weight1 = Convert.ToDouble(Console.ReadLine());

            //    Console.Write("Delivery Fee: ");
            //    decimal deliveryFee1 = Convert.ToDecimal(Console.ReadLine());

            //    Console.Write("Street Number: ");
            //    int number1 = Convert.ToInt32(Console.ReadLine());

            //    Console.Write("Street: ");
            //    string street1 = Console.ReadLine();

            //    Console.Write("City: ");
            //    string city1 = Console.ReadLine();

            //    DeliveryAddress address1 =
            //        new DeliveryAddress(number1, street1, city1);


            //    StandardShipment standard = new StandardShipment(
            //    trackingCode1,
            //    description1,
            //    weight1,
            //    deliveryFee1,
            //    address1
            //);


            //    Console.WriteLine("\nEnter Express Shipment Details:");

            //    Console.Write("Tracking Code: ");
            //    string trackingCode2 = Console.ReadLine();

            //    Console.Write("Description: ");
            //    string description2 = Console.ReadLine();

            //    Console.Write("Weight: ");
            //    double weight2 = Convert.ToDouble(Console.ReadLine());

            //    Console.Write("Delivery Fee: ");
            //    decimal deliveryFee2 = Convert.ToDecimal(Console.ReadLine());

            //    Console.Write("Street Number: ");
            //    int number2 = Convert.ToInt32(Console.ReadLine());

            //    Console.Write("Street: ");
            //    string street2 = Console.ReadLine();

            //    Console.Write("City: ");
            //    string city2 = Console.ReadLine();

            //    Console.Write("Extra Fee: ");
            //    decimal extraFee = Convert.ToDecimal(Console.ReadLine());

            //    DeliveryAddress address2 =
            //        new DeliveryAddress(number2, street2, city2);

            //    ExpressShipment express = new ExpressShipment(
            //        trackingCode2,
            //        description2,
            //        weight2,
            //        deliveryFee2,
            //        address2,
            //        extraFee
            //    );

            //    Console.WriteLine("\nEnter International Shipment Details:");

            //    Console.Write("Tracking Code: ");
            //    string trackingCode3 = Console.ReadLine();

            //    Console.Write("Description: ");
            //    string description3 = Console.ReadLine();

            //    Console.Write("Weight: ");
            //    double weight3 = Convert.ToDouble(Console.ReadLine());

            //    Console.Write("Delivery Fee: ");
            //    decimal deliveryFee3 = Convert.ToDecimal(Console.ReadLine());

            //    Console.Write("Street Number: ");
            //    int number3 = Convert.ToInt32(Console.ReadLine());

            //    Console.Write("Street: ");
            //    string street3 = Console.ReadLine();

            //    Console.Write("City: ");
            //    string city3 = Console.ReadLine();

            //    Console.Write("Customs Fee: ");
            //    decimal customsFee = Convert.ToDecimal(Console.ReadLine());

            //    Console.Write("DestinationCountry: ");
            //    string DestinationCountry = Console.ReadLine();

            //    DeliveryAddress address3 =
            //        new DeliveryAddress(number3, street3, city3);

            //    InternationalShipment international =
            //        new InternationalShipment(
            //            trackingCode3,
            //            description3,
            //            weight3,
            //            deliveryFee3,
            //            address3,
            //            customsFee,
            //            DestinationCountry
            //        );


            //    center.AddShipment(standard);
            //    center.AddShipment(express);
            //    center.AddShipment(international);


            //    Console.WriteLine("\nAll Shipments");
            //    center.PrintAllShipments();


            //    Console.Write("\nEnter Tracking Code to Search: ");
            //    string searchCode = Console.ReadLine();

            //    Shipment foundShipment = center[searchCode];

            //    if (foundShipment != null)
            //    {
            //        Console.WriteLine("\nShipment Found:");
            //        foundShipment.PrintShipment();
            //    }
            //    else
            //    {
            //        Console.WriteLine("Shipment Not Found!");
            //    }


            //    Console.Write("\nEnter Tracking Code to Remove: ");
            //    string removeCode = Console.ReadLine();

            //    bool removed = center.RemoveShipment(removeCode);

            //    Console.WriteLine(
            //        removed ? "Shipment Removed Successfully!"
            //                : "Shipment Not Found!"
            //    );



            //    Console.WriteLine("\nRemaining Shipments");
            //    center.PrintAllShipments();
            //    #endregion


            //#region Q1



            ///*
            //a) What is the difference between Method Overloading and Method Overriding?

            //method Overloading static polymorphism and method Overriding dynmaic polymorphism
            //and method Overloading same name of function but different parameter but method overridding function have same name but diffrent behiavor 



            //b) What is the difference between Static Binding and Dynamic Binding?

            // Static Binding do in comileTime and use with overloading and depended on ref of parent not object from child 
            // Dynamic Binding do in runTime and use with overriding (virtual) and depended on object from child not ref of parent 

            // */


            //#region Q2
            ///*
            // * 

            //a) What is the purpose of the sealed keyword when applied to a class?

            //When we use this keyword, the class cannot be inherited.    


            //b) What is the difference between a sealed class and a sealed method?

            //in class cant be inherited but in method cant be override method


            //c) Can a sealed method be overridden? Why?

            //No, a sealed method cannot be overridden again because the sealed keyword prevents derived classes from overriding that method.


            // */




            //#endregion full example 

            //// a. Create a Driver.

            //Driver driver = new Driver(77, "Mohamed ashraf", "123");

            //Console.WriteLine(driver.ToString());

            //Console.WriteLine("-------------------------------------------");

            ////b. Create a DeliveryCenter.

            //DeliveryCenter deliveryCenter = new DeliveryCenter("Store");

            ////c. Assign the Driver to the DeliveryCenter.

            //deliveryCenter.Driver = driver;

            ////d. Create one StandardShipment.

            //StandardShipment standard = new StandardShipment("Abc", "laptob", 3, 40, new DeliveryAddress(1, "elhlaly", "assuit"));

            ////e. Create one ExpressShipment.

            //ExpressShipment express = new ExpressShipment("bcd", "iphone", 4, 50, new DeliveryAddress(2, "nasrcity", "cairo"),10);

            ////f.Create one InternationalShipment.

            //InternationalShipment International = new InternationalShipment("efg", "wallet", 5, 60, new DeliveryAddress(3, "gdfgdg", "gana"), 5, "africa");


            ////g.Add all shipments to the DeliveryCenter.

            //deliveryCenter.AddShipment(standard);
            //deliveryCenter.AddShipment(express);
            //deliveryCenter.AddShipment(International);

            //// h. Print all shipments using PrintAllShipments().

            //deliveryCenter.PrintAllShipments();

            ////i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.



            //DeliveryHelper deliveryHelper = new DeliveryHelper();

            //deliveryHelper.PrintShipmentDetails(standard);
            //deliveryHelper.PrintShipmentDetails(express);
            //deliveryHelper.PrintShipmentDetails(International);


            ////j. Demonstrate both versions of UpdateWeight().

            //Console.WriteLine("-------------------------------------------");


            //Console.WriteLine($"Original Weight : {standard.Weight} KG");

            //standard.UpdateWeight(5);

            //Console.WriteLine($"Updated Weight : {standard.Weight} KG");

            //standard.UpdateWeight(5, 0.5m);

            //Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");



            ////k. Build a Shipment[] holding mixed types and print all of them in a loop.
            //Console.WriteLine("-------------------------------------------");

            //Shipment[] shipment = new Shipment[3] {
            //standard,
            //express,
            //International
            //};

            //for (int i = 0; i < shipment.Length; i++)
            //{
            //    shipment[i].PrintShipment();

            //}



            ///* 
            //   b) Demonstrate the sealed class and sealed method (comments or code).
            //   in class cant be inherited but in method cant be override method
            //*/


            //#endregion




            #region Q1,Q2

            /*
            Q1 Abstraction

            a) What is Abstraction in Object-Oriented Programming?
            Abstraction is hiding complex implementation details and showing only the essential features to the user.
            
            b) Why is abstraction considered one of the four pillars of OOP?
            Because it reduces complexity, hides unnecessary details, and makes code easier to understand, maintain, and reuse.


            Q2 Abstract Classes vs. Interfaces

            a) What is the difference between an Abstract Class and an Interface?
            interface class fully abstraction but abstract class contain some method dont implemented and method implemented  


            b) When would you choose an Interface instead of an Abstract Class?
            because interface class fully abstraction and can implement multiple interfaces in calss.
            
            c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            No , yes
             
             
             */



            //a. Create one StandardShipment.

            //StandardShipment standard = new StandardShipment("Abc", "laptob", 3, 40, new DeliveryAddress(1, "elhlaly", "assuit"));

            ////b. Create one ExpressShipment.

            //ExpressShipment express = new ExpressShipment("bcd", "iphone", 4, 50, new DeliveryAddress(2, "nasrcity", "cairo"), 10);

            ////c.Create one InternationalShipment.

            //InternationalShipment International = new InternationalShipment("efg", "wallet", 5, 60, new DeliveryAddress(3, "gdfgdg", "gana"), 5, "africa");

            ////d. Add all shipments to the DeliveryCenter

            //DeliveryCenter deliveryCenter = new DeliveryCenter("Store");
            //deliveryCenter.AddShipment(standard);
            //deliveryCenter.AddShipment(express);
            //deliveryCenter.AddShipment(International);

            ////e.Print all shipment details.

            //Shipment[] shipment = new Shipment[] {
            //standard,
            //express,
            //International
            //};


            //deliveryCenter.PrintAllShipments();

            ////f. Print the tracking status of every shipment.


            //deliveryCenter.PrintTrackingStatuses();


            //// Print the insurance cost of every shipment.

            //deliveryCenter.PrintTrackingcost();


            ////h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.


            //ITrackable[] trackables = new ITrackable[]
            //     {
            //       standard,
            //       express,
            //       International
            //     };


            //deliveryCenter.PrintTrackingStatuses();

            ////Store the shipment objects in an IInsurable[] array and print their insurance values.


            //IInsurable[] insurables = new IInsurable[]
            //      {
            //        standard,
            //        express,
            //        International
            //      };


            //deliveryCenter.PrintTrackingcost();
            //#endregion 

            #endregion



            #region Theoretical Questions
            /*
             
             Q1 Object Copying
            
            a) What happens when you assign one object variable to another object variable?

            in this case copy refrence of object not real copy 

            b) Does assigning one object to another create a new object? Explain.

            No.Assigning one object to another does not create a new object. It copies the reference,


            c) What is the difference between copying an object and copying its reference?
             
            copying object copy real data on Heap and copying refrence copy address in stack point to object on Heap 

            ------------------------------------------------------------------------------------------------------------

            Q2 Shallow Copy vs Deep Copy

            a) What is a Shallow Copy?

            shalow copy create new object on Heap contain the same value type and adreess of refrence type 


            b) What is a Deep Copy?

            creates a new object and also creates copies of all referenced objects inside it


            c) What happens to reference-type members when a Shallow Copy is created?

            Their references are copied, 


            d) What happens to reference-type members when a Deep Copy is created?

            in Deepcopy created a new refrence contain diffrence address point to the same data


            e) Give one situation where Deep Copy would be safer than Shallow Copy.
             

            When copying a customer object that contains an address object Deep Copy is safer because changing the copied
            customers address will not affect the original customers address. 

            ------------------------------------------------------------------------------------------------------------


            Q3 Static Members

            a) What is a static field, and how is it different from an instance field?

            Static Field: Belongs to the class itself and is shared among all objects of that class
            Instance Field: Belongs to a specific object, and each object has its own copy of the field
             
            b) What is a static method? Can a static method directly access instance members?

            A Static Method belongs to the class itself not to a specific object
            No a static method cannot directly access instance members because they belong to an object It needs an object reference to access them

            c) What is a static constructor, and when is it executed?

            A Static Constructor initializes static members of a class It is executed automatically once before the class is first used

            d) What is a static class? Can you create an object from a static class?

            A Static Class is a class that contains only static members and cannot be instantiated
            No, you cannot create an object from a static class


            ------------------------------------------------------------------------------------------------------------

            Q4 Extension Methods

            a) What is an Extension Method?

            An Extension Method is a static method that allows you to add new functionality to an existing type without modifying its original code

            b) What keyword must be used in the first parameter of an extension method?

            this

            c) Where must an extension method be declared?

            static class

            d) Can an extension method access private members of the class it extends?

            No

            ------------------------------------------------------------------------------------------------------------


            Q5 Partial Classes and Partial Methods
            

            a) What is a Partial Class?
            
            A Partial Class allows a class to be split into multiple files while all parts are combined into one class during compilation


            b) Why would a developer split one class into multiple files?
            
            organize code and readability

            c) What is a Partial Method?

            A Partial Method is a method declared in one part of a partial class and implemented in another part of the same class

            d) What happens if a declared partial method has no implementation?

            If a partial method has no implementation the compiler removes its declaration and all calls to it

            */

            #endregion


            #region full ex

           

            StandardShipment standard01 = new StandardShipment("SH001", "laptob", 3, 40, new DeliveryAddress(1, "elhlaly", "assuit"));

            ExpressShipment express = new ExpressShipment("SH002", "iphone", 4, 50, new DeliveryAddress(2, "nasrcity", "cairo"), 10);

            InternationalShipment International = new InternationalShipment("SH003", "wallet", 5, 60, new DeliveryAddress(3, "gdfgdg", "gana"), 5, "africa");


            

            StandardShipment standard02 = standard01;

            Console.WriteLine($"Original Shipment : {standard01.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {standard02.TrackingCode}");


            Console.WriteLine($"Same Object : {ReferenceEquals(standard01, standard02)}");


            StandardShipment standard03 = (StandardShipment)standard01.ShallowCopy();


            Console.WriteLine($"Original Shipment Address : {standard01.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {standard03.Destination.city}");

            Console.WriteLine("Changing copied shipment address...");


            standard03.Destination.city = "Cairo";

            Console.WriteLine($"Original Shipment Address : {standard01.Destination.city}");
            Console.WriteLine($"Copied Shipment Address :  {standard03.Destination.city}");


            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard01.Destination, standard03.Destination)}");


            StandardShipment standard04 = (StandardShipment)standard01.DeepCopy();


            Console.WriteLine($"Original Shipment Address : {standard01.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {standard04.Destination.city}");


            standard04.Destination.city = "Aswan";

            Console.WriteLine("Changing copied shipment address...");


            Console.WriteLine($"Original Shipment Address : {standard01.Destination.city}");
            Console.WriteLine($"Copied Shipment Address :  {standard04.Destination.city}");

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard01.Destination, standard04.Destination)}");


            standard01.GetSummary();
            express.GetSummary();
            International.GetSummary();

            Console.WriteLine($"{standard01.TrackingCode} Is Delivered : {standard01.IsDelivered()}");
            Console.WriteLine($"{standard01.TrackingCode} Is Delivered : {International.IsDelivered()}");


            standard01.UpdateTrackingStatus("Out For Delivery");


            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            Shipment.GetTotalShipmentsCreated();


            express.UpdateTrackingStatus("Delivered");

            #endregion

        }
    }
}
