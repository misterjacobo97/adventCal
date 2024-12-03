// See https://aka.ms/new-console-template for more information

using Puzzles;
using StreamReader reader = new("./Data/day1.txt");

String data = reader.ReadToEnd();

new Day1().two(data);
