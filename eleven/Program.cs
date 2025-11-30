

using eleven;
using System.Text.RegularExpressions;



string str = Input.input;
int doIt = 1; //0 if part one
while (!IsValid(str) || doIt>0)
    {
    str = Increment(str);
    doIt--;
    }

Console.WriteLine(str);


bool IsValidCharacrter(string str)
    {
    return !(str.Contains('i') || str.Contains('o') || str.Contains('l'));
    }

bool IsValidPairs(string str)
    {
    Regex re = new Regex("([a-z])\\1");
    return re.Matches(str).Count>=2;
    }

bool IsSequential(string str)
    {

    string[] arr = ["abc","bcd","cde","def","efg","fgh","ghi","hij","ijk","jkl","klm","lmn","mno","nop","opq","pqr","qrs","rst","stu","tuv","uvw","vwx","wxy","xyz"];
    foreach (string item in arr) 
    {
        if (str.Contains(item) == true)
            {
            return true; 
            }        
    }
    return false;
    }
bool IsValid(string str)
    {
    return IsValidCharacrter(str) && IsValidPairs(str) && IsSequential(str);

    }

string Increment(string str)
    {
    char[] letters = ['a','b','c','d','e','f','g','h','i','j','k','l','m','n','o','p','q','r','s','t','u','v','w','x','y','z'];

    string newString = "";
    int incrementBy = 1;
    for (int i = str.Length-1; i >=0; i--)
        {
        int index=letters.IndexOf(str[i]);
        index += incrementBy;
        int remainder=index%letters.Length;
        int quotient=index/letters.Length;
        newString += letters[remainder];
        incrementBy = quotient;
        }
    newString = string.Join("", newString.Reverse());


    return newString;
    }