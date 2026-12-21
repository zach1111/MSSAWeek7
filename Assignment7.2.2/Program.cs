/*
7.2.2
Given a string s, reverse only all the vowels in the string and return it.
The vowels are 'a', 'e', 'i', 'o', and 'u', and they can appear in both lower and upper cases, more than once.
Example 1:
Input: s = "hello"
Output: "holle"
Example 2:
Input: s = "avacado"
Output: "ovacada"
Example 3: “intelligent”-à   i , e, i, e
Output: entillegint
*/



string[] words = ["hello", "avacado", "intelligent"];
foreach (string s in words)
{
    Console.WriteLine($"Original\t{s}\t\tVowels reversed\t{ReverseVowels(s)}");
}

string ReverseVowels(string word)
{
    List<int> vowelIndices = new();
    char[] chars = word.ToCharArray();

    for (int i = 0; i < word.Length; i++)
    {
        char lower = char.ToLower(word[i]);
        if (lower is 'a' or 'e' or 'i' or 'o' or 'u')
        {
            vowelIndices.Add(i);
        }
    }

    for (int i = 0; i < (vowelIndices.Count / 2); i++)
    {
        (chars[vowelIndices[i]], chars[vowelIndices[vowelIndices.Count - 1 - i]]) =
            (chars[vowelIndices[vowelIndices.Count - 1 - i]], chars[vowelIndices[i]]);
    }
    return new string(chars);
}