// See https://aka.ms/new-console-template for more information

int steps = 0;
int basementPos = 0;
bool foundFirst = false;
for (int i = 0; i < Input.input.Length; i++)
    {
    char _char = Input.input[i];
    if (_char.Equals('('))
        {
        steps++;
        }
    else
        {
        steps--;
        }
    if (steps == -1 && !foundFirst)
        {
        basementPos = i + 1;
        foundFirst = true;
        }
    }
Console.WriteLine(steps);
Console.WriteLine(basementPos);