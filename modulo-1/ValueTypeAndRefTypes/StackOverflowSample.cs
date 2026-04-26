using System;

namespace ValueTypeAndRefTypes;

public class StackOverflowSample
{
    public static void Print()
    {
        Console.WriteLine("Just messing up..."); // Queue and Dequeue in Stack
        Print(); // Queue in Stack
    }
}
