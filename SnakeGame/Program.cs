using System;
using System.Collections;
using System.Data;
using System.Net.Sockets;
using System.Xml.Serialization;

namespace SnakeGame
{
    internal class Program
    {
        static void CreateGameField(int x,int y,int score, int stepsTaken, int player_X = 3,int player_Y = 7)
        {
            int rows = 15+2;
            int columns=27+2;

            CheckColision(player_X, player_Y, score, stepsTaken);
            Console.Clear();

            for (int i = 0; i < rows ; i++)
            {
                for(int j = 0; j < columns; j++)
                {
                    if (i == 0 || i == rows -1 || j == 0 || j == columns-1)
                    { 
                        Console.Write("# ");
                    }
                    else if(y == i && x == j)
                    {
                        Console.Write("O ");
                    }
                    else if(i == player_Y && j == player_X)
                    {
                        Console.Write("X ");
                    }
                    else
                    { 
                        Console.Write(". ");
                    }

                }
                Console.WriteLine();
            }
            if (player_Y == y && player_X == x)
            {
                Console.Write("X ");
                int fruitY = PlaceFruit(15);
                int fruitX = PlaceFruit(27);
                CreateGameField(fruitX, fruitY, ++score, stepsTaken, player_X, player_Y);
            }
            else
            { 
                MovePlayer(x,y,player_X,player_Y, score, stepsTaken);
            }
        }

        static void MovePlayer(int x, int y, int player_X, int player_Y, int score, int stepsTaken)
        {
            var key = Console.ReadKey();

            switch(key.Key)
            {
                case ConsoleKey.UpArrow:
                    CreateGameField(x, y, score, ++stepsTaken,player_X, --player_Y);
                    break;
                case ConsoleKey.DownArrow:
                    CreateGameField(x, y, score, ++stepsTaken, player_X, ++player_Y);
                    break;
                case ConsoleKey.LeftArrow:
                    CreateGameField(x, y, score, ++stepsTaken, --player_X, player_Y);
                    break;
                case ConsoleKey.RightArrow:
                    CreateGameField(x, y, score, ++stepsTaken, ++player_X, player_Y);
                    break;
            }           
        }

        static bool CheckColision(int playerX, int playerY,int score, int stepsTaken)
        {
            if(playerY <= 0 || playerY >= 16 || playerX <= 0 || playerX >= 28)
            {
                Console.Clear();
                Console.WriteLine("Game over better luck next time.");
                Console.WriteLine($"Score: {score} \nSteps taken: {stepsTaken}");
                Environment.Exit(0);
                return true;
            }
            else
            {
                return false;
            }
        }

        static int PlaceFruit(int max,int player_x=3,int player_y = 7)
        {
            Random rnd = new Random();
            int randomValue = rnd.Next(1,max);
           
            return randomValue;
        }

        static void Main(string[] args)
        {
            int fruitY = PlaceFruit(15);
            int fruitX = PlaceFruit(27);
            CreateGameField(fruitX, fruitY, 0, 0);
        }
    }
}
