// Choose the tab Run on the right. Then: Delete First() and go through the whole result by foreach. When is each number tested?
using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine($"Result: {Quick([5, 60, 20]).First()}");

static IEnumerable<int> Quick(IEnumerable<int> source)
{
    foreach (var value in source)
    {
        Console.WriteLine($"Testing {value}");
        if (value <= 30)
            yield return value;
    }
}
