using C50_GSatTue_OOP01;
using C50_GSatTue_OOP02;
using C50_GSatTue_OOP03;
using C50_GSatTue_OOP04;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
#region  PART01,Q01
//Q1 Overloading, Overriding, and Binding
//a) What is the difference between Method Overloading and Method Overriding?
//Method Overloading: Creating more than one method with the same name but with different parameters(different number, types, or order of parameters).
//Method Overriding: Changing the implementation of an inherited method in a derived class.

//b) What is the difference between Static Binding and Dynamic Binding?
//Static binding happens at compile time, such as method overloading.
//Dynamic binding happens at runtime, such as method overriding and interface method implementation





#endregion


#region PART01,Q02
//a) What is the purpose of the sealed keyword when applied to a class?
// The sealed keyword prevents other classes from inheriting from a class, so its implementation cannot be extended or changed through inheritance

//b) What is the difference between a sealed class and a sealed method?
//Sealed Class: A sealed class cannot be inherited.
//Sealed Method: A sealed method can be inherited, but it cannot be overridden in further derived classes.

//c) Can a sealed method be overridden? Why?
//no, it can't because the keyword sealed prevent derived  classes from  override it 


#endregion

#region PART02 MAIN

DeliveryCenter d1 = new DeliveryCenter();



StandardShipment shipment1 = new StandardShipment(
    "SH001", "Laptop", 3, 80, "Cairo", "Nasr City", 10, Status.Ready);

ExpressShipment shipment2 = new ExpressShipment(
    "SH002", "Mobile Phone", 2, 60, "Cairo", "Maadi", 15, 30, Status.OutForDelivery);

InternationalShipment shipment3 = new InternationalShipment(
    "SH003", "Television", 8, 120, "Giza", "Dokki", 20, 100, "Germany", Status.Delivered);



d1.AddShipment(shipment1);
d1.AddShipment(shipment2);
d1.AddShipment(shipment3);



Console.WriteLine("==========================================");
Console.WriteLine("Delivery Center");
Console.WriteLine("==========================================");

d1.PrintAllShipments();


Console.WriteLine("==========================================");
Console.WriteLine("Tracking Status");
ITrackable[] trackableShipments = { shipment1, shipment2, shipment3 };
d1.PrintTrackingStatuses(trackableShipments);

Console.WriteLine("==========================================");
Console.WriteLine("Insurance");
IInsurable[] insurableShipments = { shipment1, shipment2, shipment3 };
d1.PrintTrackingStatuses(insurableShipments);

Console.WriteLine("==========================================");
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");


#endregion
#region OOP04 , PART01 ,Q01
//a) What is Abstraction in Object-Oriented Programming?
//Abstraction is hiding the implementation details from the user and showing only the essential features.

//b) Why is abstraction considered one of the four pillars of OOP?
//Because abstraction helps reduce complexity by hiding unnecessary implementation details


#endregion


#region OOP04, PART01, Q02

// a) What is the difference between an Abstract Class and an Interface?
//
// Abstract Class:
// - It can contain both implemented and abstract methods.
// - It can have constructors.
// - It can have fields.
// - It supports different access modifiers (public, private, protected, and internal).
// - A class can inherit from only one base class.
// - It provides common functionality and shared behavior.
//
// Interface:
// - It cannot have instance constructors.
// - Its members are public by default.
// - A class can implement multiple interfaces.
// - It represents a contract that implementing classes must follow.
// - It cannot contain instance fields.

//b) When would you choose an Interface instead of an Abstract Class?
//I choose an Interface when different classes need to implement the same contract, but they don't necessarily share the same implementation or inheritance relationship.

//c) Can a class inherit from multiple abstract classes? no,it can not inherit from multiple abstract classes --Can it implement multiple interfaces? yes,can implement multiple interfaces



#endregion





