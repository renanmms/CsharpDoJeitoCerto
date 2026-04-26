using ValueTypeAndRefTypes;

// var salary = 1000d;

// Salary.GiveRaiseWithRef2(ref salary);
// Salary.GiveRaiseWithRef(ref salary);

// Console.WriteLine($"The new salary is: {salary}");

// StackOverflowSample.Print();


// var point1 = new PointClass(1, 2);
// var point2 = new PointClass(1, 2);

// var result = point1.Equals(point2); // False because it's comparing reference types

// Console.WriteLine($"The result is: {result}");
    


// Console.WriteLine("Comparando strings");

// string texto1 = "123";
// string texto2 = "123";

// Console.WriteLine($"texto1 == texto2 = {texto1 == texto2}");
// Console.WriteLine($"texto1.Equals(texto2) = {texto1.Equals(texto2)}");


// var p1 = new MutablePoint(1, 2);
// var p2 = p1;
// p2.Y = 200;
// Console.WriteLine($"{nameof(p1)} after {nameof(p2)} is modified: {p1}");
// Console.WriteLine($"{nameof(p2)}: {p2}");

// MutateAndDisplay(p2);
// Console.WriteLine($"{nameof(p2)} after passing to a method: {p2}");

// void MutateAndDisplay(MutablePoint p)
// {
//     p.X = 100;
//     Console.WriteLine($"Point mutated in a method: {p}");
// }

// p1 after p2 is modifed: (1, 2)
// p2: (1, 200)
// Point mutated in a method: (100, 200)
// p2 after passing to a method: (1, 200)

// var n1 = new TaggedInteger(2);

// var n2 = n1;

// n1.Number = 3;
// n1.AddTag("tag1");

// Console.WriteLine($"n1: {n1}");
// Console.WriteLine($"n2: {n2}");

// var n1 = new TaggedInteger(0);
// n1.AddTag("A");
// Console.WriteLine(n1); 

// var n2 = n1;
// n2.Number = 7;
// n2.AddTag("B");

// Console.WriteLine(n1);
// Console.WriteLine(n2);

// var point1 = new Point("A", 1, 2);
// var point2 = new Point("B", 1, 2);

// var result = point1.Equals(point2);

// Console.WriteLine($"Point 1: {point1}, Point 2: {point2}.\n The result is: {result}");


var myList = new List<int>(2) { 1, 2};
Console.WriteLine(myList.Count);