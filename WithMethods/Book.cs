namespace WithMethods;

public class Book
{

    private string title;
    
    public Book()
    {
        
    }
    public Book(string title)
    {
        this.title = MakeTitleCase(title);
    }

    public void SetTitle(string newTitle)
    {
        if(newTitle.Length > 0) title = newTitle;
    }

    public string GetTitle()
    {
        return title;
    }

    private string MakeTitleCase(string phrase)
    {
        string[]words = phrase.ToLower().Split(' ');
        string newPhrase = "";
        for (int i = 0; i < words.Length; i++)
        {
            string tempWord = words[i];
            string anotherTempWord = tempWord[0].ToString();
            for (int j = 1; j < tempWord.Length; j++)
            {
                anotherTempWord += tempWord[j];
            }
            newPhrase += anotherTempWord + " ";
        }

        return newPhrase.TrimEnd();
    }
}