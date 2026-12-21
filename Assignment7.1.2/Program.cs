/*
7.1.2
2. You are given two strings word1 and word2. Merge the strings by adding letters in alternating order, starting with word1. 
If a string is longer than the other, append the additional letters onto the end of the merged string.
Return the merged string.

Example 1:
Input: word1 = "abc", word2 = "pqr"
Output: "apbqcr"
Explanation: The merged string will be merged as so:
word1: a b c
word2: p q r
merged: a p b q c r

Example 2:
Input: word1 = "ab", word2 = "pqrs"
Output: "apbqrs"
Explanation: Notice that as word2 is longer, "rs" is appended to the end.
word1: a b
word2: p q r s
merged: a p b q r s
*/


using System.Text;

string word1 = "abc";
string word2 = "pqr";
string merged = MergeStrings(word1, word2);
Console.WriteLine($"Word1 {word1}\tWord2 {word2}\tFinal {merged}");

word1 = "ab";
word2 = "pqrs";
merged = MergeStrings(word1, word2);
Console.WriteLine($"Word1 {word1}\tWord2 {word2}\tFinal {merged}");



string MergeStrings(string word1, string word2)
{
    StringBuilder result = new();

    int longerLength = Math.Max(word1.Length, word2.Length);
    for (int i = 0; i < longerLength; i++)
    {
        if (i < word1.Length) result.Append(word1[i]);
        if (i < word2.Length) result.Append(word2[i]);
    }
    return result.ToString();
}

