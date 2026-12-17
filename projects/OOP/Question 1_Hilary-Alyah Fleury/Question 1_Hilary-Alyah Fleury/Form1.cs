using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScaryMaze
{
    public partial class Form1 : Form
    {
        private Maze maze;
        private Player player;

        public Form1()
        {
            InitializeComponent();

            // Get maze
            maze = Maze.Instance;

            // Create maze
            maze.CreateMaze();

            // Get player
            player = maze.CurrentPlayer;

            // Window settings
            this.Text = "Scary Maze";
            this.ClientSize = new Size(420, 460);
            this.KeyPreview = true;
            this.DoubleBuffered = true;

            // Events
            this.Paint += Form1_Paint;
            this.KeyDown += Form1_KeyDown;
        }

        // Draw everything
        private void Form1_Paint(
            object sender, PaintEventArgs e)
        {
            maze.Draw(e.Graphics);

            // Display player information
            e.Graphics.DrawString(
                "Energy: " + player.Energy +
                "     Lives: " + player.Lives +
                "     Diamonds: " + player.Diamonds,
                new Font("Arial", 11, FontStyle.Bold),
                Brushes.Black,
                10, 410
            );

            e.Graphics.DrawString(
                "Press D to use diamonds: " +
                player.Use_Diamonds,
                new Font("Arial", 10),
                Brushes.Black,
                10, 435
            );
        }

        // Keyboard controls
        private void Form1_KeyDown(
            object sender, KeyEventArgs e)
        {
            // Stop movement if game is over
            if (player.Lives <= 0)
                return;

            if (e.KeyCode == Keys.Up)
            {
                player.Current_Direction = Direction.UP;
            }
            else if (e.KeyCode == Keys.Down)
            {
                player.Current_Direction = Direction.DOWN;
            }
            else if (e.KeyCode == Keys.Left)
            {
                player.Current_Direction = Direction.LEFT;
            }
            else if (e.KeyCode == Keys.Right)
            {
                player.Current_Direction = Direction.RIGHT;
            }
            else if (e.KeyCode == Keys.D)
            {
                player.Use_Diamonds =
                    !player.Use_Diamonds;

                this.Invalidate();
                return;
            }
            else
            {
                return;
            }

            // Move player
            player.Move();

            // Refresh screen
            this.Invalidate();
        }
    }
}
