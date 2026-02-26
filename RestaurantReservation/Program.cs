// See https://aka.ms/new-console-template for more information
using RestaurantReservation;
Console.WriteLine("Hello, World!");

var crudTests = new DemoTest(new ());
var methodTests = new MethodTest();

await crudTests.Test();
await methodTests.Test();