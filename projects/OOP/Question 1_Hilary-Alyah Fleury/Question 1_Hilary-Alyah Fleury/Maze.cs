using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScaryMaze
{
    public class Maze
    {
        // Singleton
        private static Maze instance = new Maze();

        public static Maze Instance
        {
            get { return instance; }
        }

        // Maze properties
        public int Rows { get; set; }
        public int Columns { get; set; }

        public Entity[,] Entity_Data { get; set; }

        public Player CurrentPlayer { get; set; }

        // Constructor
        private Maze()
        {
            Rows = 10;
            Columns = 10;

            Entity_Data = new Entity[Rows, Columns];
        }

        // Create maze
        public void CreateMaze()
        {
            Entity_Data = new Entity[Rows, Columns];

            // Add outside walls
            for (int row = 0; row < Rows; row++)
            {
                AddEntity(new Item(row, 0, ItemType.Wall));
                AddEntity(new Item(row, Columns - 1, ItemType.Wall));
            }

            for (int column = 0; column < Columns; column++)
            {
                AddEntity(new Item(0, column, ItemType.Wall));
                AddEntity(new Item(Rows - 1, column, ItemType.Wall));
            }

            // Add items
            AddEntity(new Item(2, 2, ItemType.Apple));
            AddEntity(new Item(3, 3, ItemType.Diamond));
            AddEntity(new Item(4, 4, ItemType.Door));
            AddEntity(new Item(7, 7, ItemType.Award));

            // Add ghosts
            AddEntity(new Ghost(2, 5));
            AddEntity(new Ghost(5, 5));

            // Create player separately
            CurrentPlayer = new Player(1, 1);
        }

        // Add entity
        public void AddEntity(Entity entity)
        {
            if (entity != null)
            {
                Entity_Data[entity.Row, entity.Column] = entity;
            }
        }

        // Remove entity
        public void RemoveEntity(int row, int column)
        {
            if (row >= 0 && row < Rows &&
                column >= 0 && column < Columns)
            {
                Entity_Data[row, column] = null;
            }
        }

        // Draw maze
        public void Draw(Graphics g)
        {
            int size = 40;

            // Draw background
            g.Clear(Color.White);

            // Draw entities
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    if (Entity_Data[row, column] != null)
                    {
                        Entity_Data[row, column].Draw(g);
                    }
                }
            }

            // Draw player
            if (CurrentPlayer != null)
                CurrentPlayer.Draw(g);

            // Draw grid
            for (int i = 0; i <= Rows; i++)
            {
                g.DrawLine(
                    Pens.LightGray,
                    0, i * size,
                    Columns * size, i * size
                );
            }

            for (int i = 0; i <= Columns; i++)
            {
                g.DrawLine(
                    Pens.LightGray,
                    i * size, 0,
                    i * size, Rows * size
                );
            }
        }

        // Game winner
        public void GameWinner()
        {
            MessageBox.Show(
                "Congratulations! You Won!",
                "Scary Maze"
            );
        }

        // Game over
        public void GameOver()
        {
            MessageBox.Show(
                "Game Over!",
                "Scary Maze"
            );
        }
    }
}
