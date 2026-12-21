/*
7.2.3
3. Given two strings s and t, return true if t is an anagram of s, and false otherwise.
An Anagram is a word or phrase formed by rearranging the letters of a different word or phrase, 
typically using all the original letters exactly once.
Example 1:
Input: s = "anagram", t = "nagaram"
Output: true
Example 2:
Input: s = "rat", t = "car"
Output: false
*/

string word1 = "anagram";
string word2 = "nagaram";
Console.WriteLine($"{word1}\t{word2}\tAnagrams?\t{CheckForAnagram(word1, word2)}");

word1 = "rat";
word2 = "car";
Console.WriteLine($"{word1}\t{word2}\tAnagrams?\t{CheckForAnagram(word1, word2)}");



bool CheckForAnagram(string word1, string word2)
{
    if (word1.Length != word2.Length) return false;

    Dictionary<char, int> frequencies = new();

    foreach (char letter in word1)
    {
        frequencies.TryGetValue(letter, out int count);
        frequencies[letter] = count + 1;
    }
    foreach (char letter in word2)
    {
        if (!frequencies.TryGetValue(letter, out int count) || count <= 0)
        {
            return false;
        }
        frequencies[letter] = count - 1;
    }
    return true;
}