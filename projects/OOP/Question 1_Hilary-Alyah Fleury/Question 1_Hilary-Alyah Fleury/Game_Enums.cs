using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMaze
{
    public enum Direction
    {
        NONE,
        UP,
        DOWN,
        LEFT,
        RIGHT
    }

    public enum ItemType
    {
        Award,
        Door,
        Diamond,
        Apple,
        Wall
    }

    public delegate void Game_Event();
}
