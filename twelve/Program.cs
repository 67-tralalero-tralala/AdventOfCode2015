// See https://aka.ms/new-console-template for more information


using System.Text.RegularExpressions;
using twelve;

Regex re = new Regex("-?\\d+");

MatchCollection matches = re.Matches(Input.text);
int value = 0;



foreach (Match match in matches)
    {
    value += int.Parse(match.Value);

    }


Console.WriteLine(value);

