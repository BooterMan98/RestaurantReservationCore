// See https://aka.ms/new-console-template for more information
using RestaurantReservation;
Console.WriteLine("Hello, World!");

var crudTests = new DemoTest(new ());
var methodTests = new MethodTest();
var viewTests = new ViewTest();
var functionTests = new FunctionTest();

await crudTests.Test();
await methodTests.Test();
await viewTests.Test();
await functionTests.Test();