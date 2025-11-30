using seven;
using six;

Dictionary<string, Wire> wires= new Dictionary<string, Wire>();
List<string> copiedLines= Input.lines.ToList();
bool isPartTwo = true;
while (copiedLines.Count > 0)
    {
    List<string> copiedLinesTemp = new List<string>();

    foreach (string line in copiedLines)
        {
        string[] keyWords = line.Split(' ');
        if (keyWords.Contains(Operator.and) || keyWords.Contains(Operator.or) || keyWords.Contains(Operator.leftShift) || keyWords.Contains(Operator.rightShift))
            {
            string xOne = keyWords[0];
            string xTwo = keyWords[2];
            string y = keyWords[4];
            DoubleVariableCalculator(wires, copiedLinesTemp, line, keyWords, xOne, xTwo, y);
            }
        else if (keyWords.Contains(Operator.not))
            {
            string xOne = keyWords[1];
            string y = keyWords[3];
            SingleVariableCalculator(wires, copiedLinesTemp, line, xOne, y);
            }
        else
            {
            string xOne = keyWords[0];
            string y = keyWords[2];
            AssignOperator(wires, copiedLinesTemp, line, xOne, y);
            }
        }
    copiedLines = copiedLinesTemp;
    }

void AddWire(string y, int value)
    {
    if (wires.ContainsKey(y))
        {
        wires[y].value = value;
        }
    else
        {
        wires.Add(y, new Wire(y, value));
        }
    if (isPartTwo)
        {
        if (wires.ContainsKey("b"))
            {
            wires["b"].value = 3176;
            }
        }
    }

int DoubleVariableOperator(string[] keyWords, int xOneOutS, int xTwoOutS, int value)
    {
    if (keyWords.Contains(Operator.and))
        {
        return Operator.And(xOneOutS, xTwoOutS);
        }
    else if (keyWords.Contains(Operator.or))
        {
        return Operator.Or(xOneOutS, xTwoOutS);
        }
    else if (keyWords.Contains(Operator.leftShift))
        {
        return Operator.LeftShift(xOneOutS, xTwoOutS);
        }
    else if (keyWords.Contains(Operator.rightShift))
        {
        return Operator.RightShift(xOneOutS, xTwoOutS);
        }

    return value;
    }

void DoubleVariableCalculator(Dictionary<string, Wire> wires, List<string> copiedLinesTemp, string line, string[] keyWords, string xOne, string xTwo, string y)
    {
    if (wires.ContainsKey(xOne) && wires.ContainsKey(xTwo))
        {
        int value = 0;
        value = DoubleVariableOperator(keyWords, wires[xOne].value, wires[xTwo].value, value);
        AddWire(y, value);
        }
    else if (int.TryParse(xOne, out int xOneOut) && wires.ContainsKey(xTwo))
        {
        int value = 0;
        value = DoubleVariableOperator(keyWords, xOneOut, wires[xTwo].value, value);
        AddWire(y, value);
        }
    else if (wires.ContainsKey(xOne) && int.TryParse(xTwo, out int xTwoOut))
        {
        int value = 0;
        value = DoubleVariableOperator(keyWords, wires[xOne].value, xTwoOut, value);
        AddWire(y, value);
        }
    else if (int.TryParse(xOne, out int xOneOutS) && int.TryParse(xTwo, out int xTwoOutS))
        {
        int value = 0;
        value = DoubleVariableOperator(keyWords, xOneOutS, xTwoOutS, value);
        AddWire(y, value);
        }
    else
        {
        copiedLinesTemp.Add(line);
        }
    }

void SingleVariableCalculator(Dictionary<string, Wire> wires, List<string> copiedLinesTemp, string line, string xOne, string y)
    {
    if (wires.ContainsKey(xOne))
        {
        int value = Operator.Not(wires[xOne].value); ;

        AddWire(y, value);
        }
    else if (int.TryParse(xOne, out int xOneOut))
        {
        int value = Operator.Not(xOneOut);

        AddWire(y, value);
        }
    else
        {
        copiedLinesTemp.Add(line);
        }
    }

void AssignOperator(Dictionary<string, Wire> wires, List<string> copiedLinesTemp, string line, string xOne, string y)
    {
    if (wires.ContainsKey(xOne))
        {
        int value = wires[xOne].value;

        AddWire(y, value);
        }
    else if (int.TryParse(xOne, out int xOneOut))
        {
        int value = xOneOut;

        AddWire(y, value);
        }
    else
        {
        copiedLinesTemp.Add(line);
        }
    }

foreach (var item in wires)
    {
    Console.WriteLine(item.Value);
    }