// Choose the tab Run on the right. Then: Change the second OrderBy to ThenBy.
using System;
using System.Collections.Generic;
using System.Linq;

List<Meal> meals =
[
    new("Lemonade",   "Drink",   5),
    new("Lemon cake", "Dessert", 60),
    new("Pancakes",   "Dessert", 20),
    new("Bread",      "Pastry",  180),
    new("Hot water",  "Drink",   3)
];

var first = meals
    .OrderBy(meal => meal.Type)
    .OrderBy(meal => meal.Minutes)
    .First();

Console.WriteLine(first.Name);

record Meal(string Name, string Type, int Minutes);
