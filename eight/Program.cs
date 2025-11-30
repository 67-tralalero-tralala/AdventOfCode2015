

using six;
using System.Text.RegularExpressions;

int totalCharacter = 0;
int actualCharacter= 0;
int actualCharacterEscaper = 0;
foreach (string line in Input.lines)
    {
        totalCharacter += line.Length;
        actualCharacter += Regex.Unescape(line).Length-2;
        int valueToAdd = 4;
        string escaped = Regex.Escape(line);
        if (escaped.Count(x => x.Equals('"'))>2)
        {
        valueToAdd += escaped.Count(x => x.Equals('"')) - 2;
        }


        actualCharacterEscaper += escaped.Length+valueToAdd;
        Console.WriteLine($"{line} {Regex.Escape(line).Length + valueToAdd}");
    }

Console.WriteLine($"{totalCharacter - actualCharacter}");

Console.WriteLine($"{actualCharacterEscaper-totalCharacter}");
