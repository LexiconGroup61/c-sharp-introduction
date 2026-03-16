// See https://aka.ms/new-console-template for more information

/* 
using console;

console.ConsoleService helper = new ConsoleService();
helper.MethodHelper();

Console.ReadLine();
*/



Console.WriteLine("a. FIRST, second");
Console.WriteLine("b. SECOND, first");
Console.WriteLine("c. FIRST SECOND");
string menuChoice = Console.ReadLine();

string userEntry = Console.ReadLine();
string[] wordsEntered = userEntry.Split(' ');
string phraseToWrite = "";
switch (menuChoice.ToLower())
{
    case "a":
        phraseToWrite = $"{wordsEntered[0].ToUpper()}, {wordsEntered[1].ToLower()}";
        break;
    case "b":
        phraseToWrite = $"{wordsEntered[1].ToUpper()}, {wordsEntered[0].ToLower()}";
        break;
    case "c":
        phraseToWrite = $"{wordsEntered[0].ToUpper()} {wordsEntered[1].ToUpper()}";
        break;
    default:
        phraseToWrite = "The chosen option is not valid";
        break;
}

Console.WriteLine(phraseToWrite);
Console.ReadLine();

// Thursday content

Random randomizer = new Random();
int randomNumber = randomizer.Next(6) + 1 ;       // 1-6
Console.WriteLine(randomNumber);


string entry = "";
bool entryNeeded = true;

while (entryNeeded)
{
    entry = Console.ReadLine();
    if (entry.Length < 4)
    {
        Console.WriteLine("The entry must be longer than 3 letters");
        continue;
    }
    Console.WriteLine("Entry successful");
    break;
};

Console.WriteLine("Out of the loop");
Console.ReadLine();

do
{
    entry = Console.ReadLine();
    if (entry.Length > 3)
    {
        entryNeeded = false;
    }
    else
    {
        Console.WriteLine("The entry must be longer than 3 letters");
    }
} while (entryNeeded);


Console.ReadLine();
// Wednesday content

string[] wordsForWednesday = ["Health", "Bananas", "Small cow", "Big flower"];
int amount = 0;
for (int i = 0; i < wordsForWednesday.Length; i++)
{
    Console.WriteLine(wordsForWednesday[i]);
}
int[] bankThing = [5506, 291, 500, 482, 963];
Console.ReadLine();



for (int i = 0; i < 9; i++)
{
    if (i % 2 > 0)
    {
        Console.ResetColor();
        if (i == 3)
        {
            Console.WriteLine($"{i + 1}. Test of loops (this is the fourth)");
        }
        else
        {
            Console.WriteLine($"{i + 1}. Test of loops");    
        }
    }
    else
    {
        Console.BackgroundColor = ConsoleColor.Red;
        Console.ForegroundColor = ConsoleColor.Black;
        if (i == 3)
        {
            Console.WriteLine($"{i + 1}. Test of loops (this is the fourth)");
        }
        else
        {
            Console.WriteLine($"{i + 1}. Test of loops");    
        }
    }
    
    Console.Write(i/2);
    Console.Write(", ");
    Console.WriteLine(i % 2 > 0);
}

int x = 0;
Console.WriteLine(--x);


Console.ReadLine();

Console.Clear();

// Tuesday content

string userName = "greg@hotmail.com";
int userAge = 34;
bool isAlive = true;
string adminAge = "34";

Console.WriteLine("Enter some words:");
string userResponse = Console.ReadLine();
bool isBird = userResponse == "I'm a happy bird";
bool isPuppy = userResponse == "I'm a sad puppy";
string transformedText = userResponse.ToLower();
bool startsWithFrogs = transformedText.StartsWith("frogs");
bool endsWithFrogs = transformedText.EndsWith("frogs");
bool containsFrogs = transformedText.Contains("frogs");
bool isQuestion = userResponse.EndsWith("?");
bool isSpecialCase = userResponse.StartsWith("@");

char firstLetter = userResponse[0];
char[] letters = userResponse.ToCharArray();
char[] otherLetters = "This is some text".ToCharArray();


if (isBird)
{
    Console.WriteLine("Good for you!");
} else if (userResponse.Length > 7)
{
    Console.WriteLine("That is a mighty long sentence!");
} else if (userResponse.Length > 5)
{
    Console.WriteLine("Not so long, but still a long sentence");
}
else
{
    Console.WriteLine("You can become a bird");
}

if (isPuppy)
{
    Console.WriteLine("I'm sorry to hear that!");
}

if (userResponse.Length > 5)
{
    Console.WriteLine("That is a mighty long sentence!");
}


Console.ReadLine();


// Monday content
Console.ReadLine();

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
