using System.Text.RegularExpressions;
using two;


PartTwo();
bool MatchAllPartTwo(string str)
    {
    return MatchRegexRepeat(str) && MatchRegexPair(str) ;
    }

bool MatchRegexRepeat(string str)
    {
    string pattern = @"(.)(?!\1)(.)\1";
    Regex re = new Regex(pattern);
    return re.IsMatch(str);
    }
bool MatchRegexPair(string str)
    {
    string pattern = @"\b\w*(\w{2})\w*\1";
    Regex re = new Regex(pattern);
    return re.IsMatch(str);
    }



//PartOne();

bool MatchAllPartOne(string str)
    {
    return MatchesRegex(str) && NoBadString(str) && ContainVowel(str);
    }

bool MatchesRegex(string str)
    {
    string pattern = @"([a-zA-Z])\1";
    Regex re = new Regex(pattern);
    return re.IsMatch(str);
    }

bool NoBadString(string str)
    {
    List<string> badStrings = ["ab", "cd", "pq", "xy"];
    foreach (string badString in badStrings)
        {
        if (str.Contains(badString, StringComparison.OrdinalIgnoreCase) == true)
            {
            return false;
            }
        }
    return true;
    }

bool ContainVowel(string str)
    {
    List<char> vowels = ['a', 'e', 'i', 'o', 'u'];
    int numOfVowel = 0;


    foreach (char vowel in vowels)
        {
        numOfVowel += str.Count(vowel);
        }
    return numOfVowel > 2;
    }

void PartOne()
    {
    int NumOfGoodStrings = 0;


    foreach (string word in Input.words)
        {
        if (MatchAllPartOne(word))
            {
            NumOfGoodStrings++;
            Console.WriteLine(word);


            }
        }

    Console.WriteLine(NumOfGoodStrings);
    }


void PartTwo()
    {
    int NumOfGoodStrings = 0;


    foreach (string word in Input.words)
        {
        if (MatchAllPartTwo(word))
            {
            NumOfGoodStrings++;
            Console.WriteLine(word);


            }
        }

    Console.WriteLine(NumOfGoodStrings);
    }