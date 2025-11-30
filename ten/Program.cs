// See https://aka.ms/new-console-template for more information
using System.Text.RegularExpressions;
using ten;

string str = Input.input;
int doIt = 50;//40 for part one
for (int x = 0; x < doIt; x++)
    {
    

    str = NextString(str);

    }
Console.WriteLine(str.Length);
string NextString(string str)
    {
    Regex re = new Regex("(\\d)\\1*");

    string[] strings = re.Matches(str).Select(x=>x.Value).ToArray();
    string[] newString = strings.Select(x => $"{x.Length}{x[0]}").ToArray();
    return string.Join("", newString);
    }