// See https://aka.ms/new-console-template for more information
using three;

OnlySanta();
SantaWithRobot();
void OnlySanta()
    {
    Vector2D zero = new Vector2D(0, 0);
    List<Vector2D> vector2Ds = [zero];
    foreach (char direction in Input.inputOnlySanta)
        {
        Vector2D lastVec = vector2Ds.LastOrDefault(zero);

        if (direction.Equals(Vector2D.EAST))
            {
            Vector2D newVec = new Vector2D(1, 0);
            vector2Ds.Add(newVec + lastVec);
            }
        else if (direction.Equals(Vector2D.WEST))
            {
            Vector2D newVec = new Vector2D(-1, 0);
            vector2Ds.Add(newVec + lastVec);
            }
        else if (direction.Equals(Vector2D.NORTH))
            {
            Vector2D newVec = new Vector2D(0, 1);
            vector2Ds.Add(newVec + lastVec);
            }
        else
            {
            Vector2D newVec = new Vector2D(0, -1);
            vector2Ds.Add(newVec + lastVec);
            }
        }
    List<Vector2D> unique = vector2Ds.Distinct(zero).ToList();


    Console.WriteLine(unique.Count);
    }

void SantaWithRobot()
    {
    Vector2D zero = new Vector2D(0, 0);
    List<Vector2D> vector2Dsanta = [zero];
    List<Vector2D> vector2Drobot = [];
    for (int i = 0; i < Input.inputSantaRobot.Length; i++)
        {
        Vector2D lastVecSanta = vector2Dsanta.LastOrDefault(zero);
        Vector2D lastVecRobot = vector2Drobot.LastOrDefault(zero);

        char direction = Input.inputSantaRobot[i];
        if (direction.Equals(Vector2D.EAST))
            {
            Vector2D newVec = new Vector2D(1, 0);
            if (i % 2 == 0)
                {
                vector2Dsanta.Add(newVec + lastVecSanta);

                }
            else
                {
                vector2Drobot.Add(newVec + lastVecRobot);

                }
            }
        else if (direction.Equals(Vector2D.WEST))
            {
            Vector2D newVec = new Vector2D(-1, 0);
            if (i % 2 == 0)
                {
                vector2Dsanta.Add(newVec + lastVecSanta);

                }
            else
                {
                vector2Drobot.Add(newVec + lastVecRobot);

                }
            }
        else if (direction.Equals(Vector2D.NORTH))
            {
            Vector2D newVec = new Vector2D(0, 1);
            if (i % 2 == 0)
                {
                vector2Dsanta.Add(newVec + lastVecSanta);

                }
            else
                {
                vector2Drobot.Add(newVec + lastVecRobot);

                }
            }
        else
            {
            Vector2D newVec = new Vector2D(0, -1);
            if (i % 2 == 0)
                {

                vector2Dsanta.Add(newVec + lastVecSanta);

                }
            else
                {
                vector2Drobot.Add(newVec + lastVecRobot);

                }
            }
        //Console.WriteLine($"{ direction} {direction.Equals(Vector2D.NORTH)}");


        }
    vector2Dsanta.AddRange(vector2Drobot);
    List<Vector2D> unique = vector2Dsanta.Distinct(zero).ToList();

    
    Console.WriteLine(unique.Count);
    }

