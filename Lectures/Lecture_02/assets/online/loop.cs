// Choose the tab Run on the right. Then: Repair the first loop so that it prints 012. There are two ways.
using System;
using System.Collections.Generic;

List<Func<int>> functions = [];

for (var i = 0; i < 3; i++)
    functions.Add(() => i);

foreach (var function in functions)
    Console.Write(function());
