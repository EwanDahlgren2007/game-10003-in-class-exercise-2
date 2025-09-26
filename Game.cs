// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{

    public class Game
    {
        int count = 100;

        // make empty arrays for x and y positions with 100 slots
        float[] xCoords = new float[100];
        float[] yCoords = new float[100];
        public void Setup()
        {
            Window.SetSize(400, 400);
            Window.SetTitle("Coloured Circles");
            Window.TargetFPS = 60;

            // generate 100 x,y pairs of positions
            for (int i = 0; i < count; i++)
            {
                xCoords[i] = Random.Float(0, 400);
                yCoords[i] = Random.Float(0, 400);
            }
        }


        public void Update()
        {
            for (int i = 0; i < count; i++)
            {
                Window.ClearBackground(Color.White);

                Draw.FillColor = Color.Blue;

                xCoords[i] = 1.0f * Time.DeltaTime;

                float x = xCoords[i];
                float y = yCoords[i];

                Draw.Circle(x, y, 25.0f);
            }

            

        }
    }

}
