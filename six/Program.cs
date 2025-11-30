using six;
using System.Text.RegularExpressions;

Dictionary<int, Dictionary<int, bool>> gridOnOffButton = new Dictionary<int, Dictionary<int, bool>>();
Dictionary<int, Dictionary<int, int>> gridBrightness = new Dictionary<int, Dictionary<int, int>>();


AddLights();


foreach (string line in Input.lines)
    {
    MatchCollection matches = GetCord(line);

    int startX = Convert.ToInt32(matches[0].Value);
    int startY = Convert.ToInt32(matches[1].Value);

    int endX = Convert.ToInt32(matches[2].Value);
    int endY = Convert.ToInt32(matches[3].Value);

    for (int x = startX; x <= endX; x++)
        {
        for (int y = startY; y <= endY; y++)
            {
            if (line.Contains(Input.TurnOn,StringComparison.OrdinalIgnoreCase) == true)
                {
                TurnOnLight(x, y);
                }
            else if (line.Contains(Input.TurnOff, StringComparison.OrdinalIgnoreCase) == true)
                {
                TurnOffLight(x, y);
                }
            else if (line.Contains(Input.Toggle, StringComparison.OrdinalIgnoreCase) == true)
                {
                ToggleLight(x, y);
                }


            }
        }
    }



int totalOnLight = 0;

foreach (var row in gridOnOffButton)
    {
    foreach (var column in row.Value)
        {
        if (column.Value)
            {
            totalOnLight++;
            
            }
        }
    }

int totalBirghtNess = 0;

foreach (var row in gridBrightness)
    {
    foreach (var column in row.Value)
        {
        totalBirghtNess += column.Value;
        if (column.Value < 0)
            {
            Console.WriteLine("negative");
            }
        }
    }

Console.WriteLine($"Total on lights: {totalOnLight}, total brightness: {totalBirghtNess}");
MatchCollection GetCord(string str)
    {
    string pattern = @"\d+";
    Regex re = new Regex(pattern);
    MatchCollection matches = re.Matches(str);
    return matches;
    }

void TurnOffLight(int x, int y)
    {
    gridOnOffButton[x][y] = false;
    gridBrightness[x][y]-=1;
    if (gridBrightness[x][y] < 0)
        {
        gridBrightness[x][y] = 0;
        }

    }
void TurnOnLight(int x, int y)
    {
    gridOnOffButton[x][y] = true;
    gridBrightness[x][y] += 1;

    }
void ToggleLight(int x, int y)
    {
    gridOnOffButton[x][y] = !gridOnOffButton[x][y];
    gridBrightness[x][y] += 2;
    }

void AddLights()
    {
    int min = 0;
    int max = 999;

    for (int x = min; x <= max; x++)
        {
        for (int y = min; y <= max; y++)
            {
            if (gridOnOffButton.ContainsKey(x))
                {
                gridOnOffButton[x].Add(y, false);
                gridBrightness[x].Add(y, 0);

                }
            else
                {
                gridOnOffButton.Add(x, new Dictionary<int, bool>() { { y, false } });
                gridBrightness.Add(x, new Dictionary<int, int>() { { y, 0 } });

                }

            }
        }
    }