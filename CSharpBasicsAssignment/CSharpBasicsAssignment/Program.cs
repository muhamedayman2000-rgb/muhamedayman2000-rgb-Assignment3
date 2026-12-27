// .csproj    : project settings (output type, .NET version, packages).
// Program.cs : the code file that holds the entry point (Main).
// obj/       : temporary files created while building.
// bin/       : the final build output (.dll / .exe).
//
// Solution format: this project uses the classic .sln file.
// One advantage of .slnx (not used): it is shorter XML, easier to read and merge in Git.

// File-scoped namespace: ends with ";" instead of { }, so the whole file
// belongs to it and the code needs one level less of indentation.
namespace CSharpBasicsAssignment;

// Struct = value type 
public struct Point
{
    public int X;
    public int Y;
}

class Program
{
    // Field scope: visible to all methods inside this class
    private static string studentName = "Mohamed Ayman";

    static void Main()
    {
        Console.WriteLine("=== PART A: Project & Structure ===");
        Console.WriteLine("See the comments at the top of Program.cs");

        Console.WriteLine("\n=== PART B: Variables, Types & Casting ===");
        RunTypesDemo();

        Console.WriteLine("\n=== PART C: Value vs Reference ===");
        RunValueVsReferenceDemo();

        Console.WriteLine("\n=== PART D: Scope & Operators ===");
        RunScopeDemo();
        RunCompoundDemo();
        RunBitwiseDemo();

        Console.WriteLine("\n=== PART F: Single Number ===");
        Console.WriteLine(FindSingleNumber(new int[] { 4, 1, 2, 1, 2 }));  // 4
        Console.WriteLine(FindSingleNumber(new int[] { 7, 3, 7 }));        // 3
    }

    // ---------- PART B ----------
    static void RunTypesDemo()
    {
        int age = 22;
        long population = 110000000L;   
        double height = 1.75;
        decimal salary = 5000.50m;      
        bool isStudent = true;
        char grade = 'A';
        string city = "Cairo";
        var score = 95;                 // compiler decides it is int

        Console.WriteLine($"int: {age} -> {age.GetType()}");
        Console.WriteLine($"long: {population} -> {population.GetType()}");
        Console.WriteLine($"double: {height} -> {height.GetType()}");
        Console.WriteLine($"decimal: {salary} -> {salary.GetType()}");
        Console.WriteLine($"bool: {isStudent} -> {isStudent.GetType()}");
        Console.WriteLine($"char: {grade} -> {grade.GetType()}");
        Console.WriteLine($"string: {city} -> {city.GetType()}");
        Console.WriteLine($"var: {score} -> {score.GetType()}");

        // Implicit conversion: no cast needed because the target type
        // can hold every possible value of the source type (no data loss).
        long bigAge = age;
        int gradeCode = grade;          // 'A' = 65
        Console.WriteLine($"int to long: {bigAge}");
        Console.WriteLine($"char to int: {gradeCode}");

        // Explicit conversion:
        // (int) cuts the fraction (truncation): 9.7 -> 9
        // Convert.ToInt32 rounds to the nearest number: 9.7 -> 10
        // (exactly .5 goes to the nearest even number: 2.5 -> 2)
        double number = 9.7;
        Console.WriteLine($"(int): {(int)number}");
        Console.WriteLine($"Convert.ToInt32: {Convert.ToInt32(number)}");

        // int / int drops the fraction; double / double keeps it.
        Console.WriteLine($"5 / 2 = {5 / 2}");
        Console.WriteLine($"5.0 / 2 = {5.0 / 2}");

        // Boxing and unboxing
        int x = 10;
        object boxed = x;               // boxing: copy the value to the heap
        Console.WriteLine($"Boxed: {boxed}");
        int unboxed = (int)boxed;       // unboxing: copy it back
        Console.WriteLine($"Unboxed: {unboxed}");

        // Parsing
        int parsed = int.Parse("42");
        Console.WriteLine($"Parse: {parsed}");

        // TryParse returns false instead of throwing an exception
        bool success = int.TryParse("abc", out int result);
        Console.WriteLine($"TryParse succeeded: {success}");
        if (!success)
        {
            Console.WriteLine("\"abc\" is not a number.");
        }

        // float to decimal
        float price = 19.99f;
        // decimal wrong = price;   // compile error
        // The compiler refuses because float and decimal store numbers
        // differently, so the conversion can lose precision or overflow.
        decimal correct = (decimal)price;
        Console.WriteLine($"float to decimal: {correct}");
    }

    // ---------- PART C ----------
    static void RunValueVsReferenceDemo()
    {
        // Experiment 1: struct
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;                  // copies the whole data
        p2.X = 99;
        // They differ because p2 is a separate copy.
        Console.WriteLine($"p1.X = {p1.X}, p2.X = {p2.X}");

        // Experiment 2: class
        Order o1 = new Order
        {
            OrderId = 1,
            CustomerName = "Ali",
            Quantity = 3,
            UnitPrice = 100m,
            TotalPrice = 0m,
            IsPaid = false,
            DiscountPercent = 10,
            ShippingCity = "Cairo",
            Priority = 'H',
            ItemCode = 123456789L
        };
        o1.CalculateTotal();

        Order o2 = o1;                  // copies the address only
        o2.IsPaid = true;
        // Both are true because o1 and o2 point to the same object on the heap.
        Console.WriteLine($"o1.IsPaid = {o1.IsPaid}, o2.IsPaid = {o2.IsPaid}");

        object boxedOrder = o1;         // no boxing, just the same address
        Order o3 = (Order)boxedOrder;
        Console.WriteLine($"Same object: {object.ReferenceEquals(o1, o3)}");

        o2.PrintSummary();

        // Explanation:
        // A local value type (like Point p1) keeps its data on the stack.
        // A class object lives on the heap, and the local variable on the stack holds its address.
        // Assigning a value type copies the data; assigning a reference type copies the address.
        // Putting a reference type in an object variable copies that address too,
        // so no new object is created.
    }

    // ---------- PART D1: Scope ----------
    static void RunScopeDemo()
    {
        PrintName();
        PrintGreeting();
        MethodScopeExample();
        BlockScopeExample();
    }

    static void PrintName()
    {
        Console.WriteLine($"Name: {studentName}");
    }

    static void PrintGreeting()
    {
        Console.WriteLine($"Hello, {studentName}");
    }

    static void MethodScopeExample()
    {
        int localNumber = 5;            // visible only inside this method
        Console.WriteLine($"Local: {localNumber}");
    }

    static void BlockScopeExample()
    {
        for (int i = 0; i < 3; i++)
        {
            int square = i * i;         // lives only inside the loop block
            Console.WriteLine($"i = {i}, square = {square}");
        }

        // Console.WriteLine(square);
        // Error CS0103: The name 'square' does not exist in the current context.
        // The same happens with i, because both belong to the loop block.
    }

    // ---------- PART D2: Compound operators ----------
    static void RunCompoundDemo()
    {
        int total = 100;

        total += 20;                    // same as: total = total + 20;
        Console.WriteLine($"+= 20 : {total}");   // 120
        total -= 10;
        Console.WriteLine($"-= 10 : {total}");   // 110
        total *= 2;
        Console.WriteLine($"*= 2  : {total}");   // 220
        total /= 4;
        Console.WriteLine($"/= 4  : {total}");   // 55
        total %= 10;
        Console.WriteLine($"%= 10 : {total}");   // 5
    }

    // ---------- PART D3: Bitwise operators ----------
    static void RunBitwiseDemo()
    {
        int a = 12;                     // 1100
        int b = 10;                     // 1010

        // a & b : 1100 & 1010 = 1000 (8)   1 only if both bits are 1
        // a | b : 1100 | 1010 = 1110 (14)  1 if any bit is 1
        // a ^ b : 1100 ^ 1010 = 0110 (6)   1 if the bits are different
        Console.WriteLine($"a & b = {a & b}");
        Console.WriteLine($"a | b = {a | b}");
        Console.WriteLine($"a ^ b = {a ^ b}");

        // In an if-condition, when the left side is false, && skips the right side,
        // but & still evaluates it.
    }

    // ---------- PART F: LeetCode 136 ----------
    static int FindSingleNumber(int[] nums)
    {
        // x ^ x = 0 and x ^ 0 = x, and the order does not matter,
        // so all pairs cancel out and only the single number stays.
        int result = 0;
        foreach (int num in nums)
        {
            result ^= num;
        }
        return result;
    }
}
