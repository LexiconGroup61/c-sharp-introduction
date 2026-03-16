// See https://aka.ms/new-console-template for more information

string[][] catalogue = [
[ "Title", "Author", "Year"],
[ "Title", "Author", "Year"],
[ "Title", "Author", "Year"]
];
string[] newBook = RegisterBook();
string[][] newCatalogue = AddToCatalogue(newBook, catalogue);
PrintCatalogue(newCatalogue);
Console.ReadLine();

string[] RegisterBook()
{
    Console.WriteLine("Enter title, author and year (space in between: ");
    string userEntry = Console.ReadLine();
    return userEntry.Split(' ');
}

string[][] AddToCatalogue(string[] bookToAdd, string[][] catalogue)
{
    string[][] updatedCatalogue = new string[catalogue.Length + 1][];
    for (int i = 0; i < catalogue.Length; i++)
    {
        updatedCatalogue[i] = catalogue[i];
    }

    updatedCatalogue[updatedCatalogue.Length - 1] = bookToAdd;
    return updatedCatalogue;
}

void PrintCatalogue(string[][] catalogue)
{
    for (int i = 0; i < catalogue.Length; i++)
    {
        for (int j = 0; j < 3; j++)
        {
            Console.WriteLine(catalogue[i][j]);
        }
    }

}


string word = WordComparison(88, "Good");
Console.WriteLine(word);

string WordComparison(int numberToUse, string confusingWord)
{
    Console.WriteLine("Enter a word");
    string newWord = Console.ReadLine();
    bool isLongerThanSeven = newWord.Length > 7;
    if (isLongerThanSeven) Console.WriteLine("Longer than seven");
    return confusingWord;
}

