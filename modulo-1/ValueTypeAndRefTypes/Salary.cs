namespace ValueTypeAndRefTypes;

public class Salary
{
    public static void GiveRaise(double salary) // Created a copy
    {
        Console.WriteLine("======= GiveRaise =======");
        salary = salary * 1.1;
    }

    public static void GiveRaiseWithRef(ref double salary)
    {

        Console.WriteLine("======= GiveRaiseWithRef =======");
        var newSalary = salary; // Created a copy
        newSalary *= 1.1;
    }

    public static void GiveRaiseWithRef2(ref double salary)
    {
        Console.WriteLine("======= GiveRaiseWithRef2 =======");
        salary *= 1.1;
    }
}
