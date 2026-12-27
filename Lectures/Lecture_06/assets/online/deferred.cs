// Choose the tab Run on the right. Then: Add ToList() after Where. What does it print now?
using System;
using System.Collections.Generic;
using System.Linq;

List<int> minutes = [5, 60, 20];
var quick = minutes.Where(value => value <= 30);

minutes.Add(3);

Console.WriteLine(quick.Count());
