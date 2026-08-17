// Leet Code 1768: Merge Strings Alternately
// Equal lengths example
using System.Text;

string word1 = "abc";
string word2 = "pqr";

// Shorter word1 example
//string word1 = "ab";
//string word2 = "pqrs";

// Longer word1 example
//string word1 = "abcd";
//string word2 = "pq";

// Declare variables
int minLength = 0;
string longerWord = word1;

//Call methods
FindMinLength(ref minLength, ref longerWord);
MergeStrings(word1, word2, longerWord, minLength);
Console.WriteLine();
Console.WriteLine(OptimizedMergeStrings(word1, word2));

void FindMinLength(ref int minLength, ref string longerWord) // Use ref so you are actually changing the declared variables and so they stay updated for the Merge Strings method
{
    if (word1.Length == word2.Length)
    {
        minLength = word1.Length; // Doesn't matter which one you choose
    }
    else
    {
        if (word1.Length < word2.Length) // Find out which length is greater and use that to iterate
        {
            minLength = word1.Length;
            longerWord = word2;
        }
        else
        {
            minLength = word2.Length;
        }
    }
}

void MergeStrings(string word1, string word2, string longerWord, int minLength)
{
    for (int i = 0; i < minLength; i++)
    {
        Console.Write(word1[i]);
        Console.Write(word2[i]);
    }

    if (word1.Length != word2.Length)
    {
        for (int i = minLength; i < longerWord.Length; i++) // Only print what is remaining
        {
            Console.Write(longerWord[i]);
        }
    }
}

static string OptimizedMergeStrings(string word1, string word2)
{
    StringBuilder mergedString = new StringBuilder();
    int i = 0;

    while (i < word1.Length || i < word2.Length)
    {
        if (i < word1.Length)
        {
            mergedString.Append(word1[i]);
        }
        if (i < word2.Length)
        {
            mergedString.Append(word2[i]);
        }
        i++;
    }
    return mergedString.ToString();
}