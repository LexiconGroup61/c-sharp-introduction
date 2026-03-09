// See https://aka.ms/new-console-template for more information

string phrase = "Hello, World!";
Console.WriteLine(phrase);

Console.WriteLine();

phrase = "Introduction";
string composedWithPhrase = $"This is an {phrase}";
Console.WriteLine(composedWithPhrase);

Console.WriteLine();

Console.WriteLine("Enter some words: ");
string enteredText = Console.ReadLine();
Console.WriteLine(enteredText);

string transformedTextA = enteredText.ToUpper();
Console.WriteLine(transformedTextA);

string transformedTextB = enteredText.ToLower();
Console.WriteLine(transformedTextB);

string[] textArray = ["of strings", "This is an array", " stop."];
Console.WriteLine(textArray[1]);

string[] wordsInEnteredText = enteredText.Split(" ");
Console.WriteLine(wordsInEnteredText[3]);

// Here the next example will be added
/*
 */ 
