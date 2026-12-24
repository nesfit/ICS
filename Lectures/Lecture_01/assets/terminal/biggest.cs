#!/usr/bin/env dotnet
#:package Spectre.Console@0.57.2
using Spectre.Console;

string folder = args.Length > 0 ? args[0] : ".";

var files = new DirectoryInfo(folder)
    .EnumerateFiles("*", SearchOption.AllDirectories)
    .OrderByDescending(file => file.Length)
    .Take(5);

var chart = new BarChart().Label("The biggest files (kB)");
foreach (var file in files)
    chart.AddItem(file.Name, file.Length / 1024, Color.Blue);
AnsiConsole.Write(chart);
