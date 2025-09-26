// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{

    public class Game
    {

        public void Setup()
        {
            Window.SetSize(400, 400);
            Window.SetTitle("Coloured Circles");
            Window.TargetFPS = 60;
        }


        public void Update()
        {
            Window.ClearBackground(Color.White);

            int[] xCoords = [25, 75, 125];
            int[] yCoords = [300, 200, 100];
            Color[] colors = [Color.Red, Color.Yellow, Color.Green];

            for (int i = 0; i < 3; i++)
            {
                Draw.FillColor = colors[i];

                float x = xCoords[i]; // 25, 75, 125
                float y = yCoords[i]; // 300, 200, 100

                Draw.Circle(x, y, 25);
            }
        }
    }

}
