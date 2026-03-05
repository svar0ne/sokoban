using Raylib_cs;
using System.Numerics;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Linq.Expressions;

class Program
{
    const int TILE_SIZE = 96;

    // 0=floor, 1=wall, 2=box, 3=player, 4=goal
    static int[,] level =
    {   
        {1,1,1,1,1,1,1,1,1,1},
        {1,1,0,0,0,0,1,0,0,1},
        {1,0,0,1,1,0,1,0,0,1},
        {1,0,0,0,0,0,0,0,0,1},
        {1,0,0,1,0,0,1,0,4,1},
        {1,0,0,1,1,1,1,0,1,1},
        {1,0,0,0,0,0,0,0,4,1},
        {1,1,1,1,1,1,1,1,1,1},
    };

    static List<(int x, int y)> boxes = new List<(int, int)>()
    {
        (4, 3),
        (5, 3),
    };

    static int playerX = 4;
    static int playerY = 4;

    static void Main()
    {
        Raylib.InitWindow(TILE_SIZE*10, TILE_SIZE*8, "sokoban");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            HandleInput();
            bool haswon = CheckWin();

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.DarkGray);
            DrawLevel();

            foreach (var box in boxes)
            {
                Raylib.DrawRectangle(
                    (int)box.x * TILE_SIZE,
                    (int)box.y * TILE_SIZE,
                    TILE_SIZE,
                    TILE_SIZE,
                    Color.Orange
                );
            }
            Raylib.DrawRectangle(
                playerX * TILE_SIZE,
                playerY * TILE_SIZE,
                TILE_SIZE,
                TILE_SIZE,
                Color.White
            );

            if (haswon)
            {
                Raylib.DrawText("LEVEL COMPLETE", 48, TILE_SIZE*3, 90, Color.Green);
            }
            
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }




    static void DrawLevel()
    {
        int rows = level.GetLength(0);
        int cols = level.GetLength(1);

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                int tile = level[y, x];

                int screenX = x * TILE_SIZE;
                int screenY = y * TILE_SIZE;

                if (tile == 1)
                {
                    Raylib.DrawRectangle(screenX, screenY, TILE_SIZE, TILE_SIZE, new Color(36, 36, 36));
                }
                else
                {
                    Raylib.DrawRectangle(screenX, screenY, TILE_SIZE, TILE_SIZE, Color.DarkGray);
                }

                if (tile == 4)
                {
                    Raylib.DrawRectangle(screenX, screenY, TILE_SIZE, TILE_SIZE, new Color(110, 110, 110));
                }
            }
        }
    }


    static void HandleInput()
    {
        int dx = 0;
        int dy = 0;

        if (Raylib.IsKeyPressed(KeyboardKey.D)) dx = 1;
        if (Raylib.IsKeyPressed(KeyboardKey.A)) dx = -1;
        if (Raylib.IsKeyPressed(KeyboardKey.W)) dy = -1;
        if (Raylib.IsKeyPressed(KeyboardKey.S)) dy = 1;

        if (dx != 0 || dy != 0)
        {
            MovePlayer(dx, dy);
        }
    }


    static void MovePlayer(int dx, int dy)
    {
        int newX = playerX + dx;
        int newY = playerY + dy;

        if (level[newY, newX] == 1)
            return;

        for (int i = 0; i < boxes.Count; i++)
        {
            if (boxes[i].x == newX && boxes[i].y == newY)
            {
                int boxNewX = newX + dx;
                int boxNewY = newY + dy;

                if (level[boxNewY, boxNewX] == 1)
                    return;

                foreach (var otherBox in boxes)
                {
                    if (otherBox.x == boxNewX && otherBox.y == boxNewY)
                        return;
                } 

                boxes[i] = (boxNewX, boxNewY); 

                break;   
            }   
        }  
        playerX = newX;
        playerY = newY;
    }


    static bool CheckWin()
    {
        foreach (var box in boxes)
        {
            if(level[box.y, box.x] != 4)
                return false;
        }

        return true;
    }






}

