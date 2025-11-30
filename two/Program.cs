// See https://aka.ms/new-console-template for more information
using two;

int totalBoxArea = 0;
int totalRibbionArea = 0;

foreach(string line in Input.linesBox)
    {
    string[] parts = line.Split('x');

    List<int> numList = [Convert.ToInt32(parts[0]), Convert.ToInt32(parts[1]), Convert.ToInt32(parts[2])];

    int l = numList[0];
    int w= numList[1];
    int h= numList[2];

    numList.Sort();

    int smallestX = numList[0];
    int smallestY = numList[1];



    int smallestArea = smallestX*smallestY;


    int area = 2*l*w + 2*w*h + 2*h *l + smallestArea;
    totalBoxArea += area;
    }


foreach (string line in Input.linesRibbion)
    {
    string[] parts = line.Split('x');

    List<int> numList = [Convert.ToInt32(parts[0]), Convert.ToInt32(parts[1]), Convert.ToInt32(parts[2])];

    int l = numList[0];
    int w = numList[1];
    int h = numList[2];
    int extra = l * h * w;

    numList.Sort();

    int smallestX = numList[0]*2;
    int smallestY = numList[1]*2;





    int area = smallestX + smallestY + extra;
    totalRibbionArea += area;
    }


Console.WriteLine(totalBoxArea);
Console.WriteLine(totalRibbionArea);

