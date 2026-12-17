using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScaryMaze
{
    public class Player : Entity
    {
        // Private fields
        private int energy;
        private int energy_max;
        private int diamonds;
        private int lives;
        private bool use_diamonds;
        private Direction current_Direction;
        private IState state;

        // Properties
        public int Energy
        {
            get { return energy; }
            set { energy = value; }
        }

        public int Energy_Max
        {
            get { return energy_max; }
            set { energy_max = value; }
        }

        public int Diamonds
        {
            get { return diamonds; }
            set { diamonds = value; }
        }

        public int Lives
        {
            get { return lives; }
            set { lives = value; }
        }

        public bool Use_Diamonds
        {
            get { return use_diamonds; }
            set { use_diamonds = value; }
        }

        public Direction Current_Direction
        {
            get { return current_Direction; }
            set { current_Direction = value; }
        }

        public IState State
        {
            get { return state; }
            set { state = value; }
        }

        // Events
        public event Game_Event Winner_Event;
        public event Game_Event Over_Event;

        // Constructor
        public Player(int row, int column)
            : base(row, column)
        {
            energy = 100;
            energy_max = 100;
            diamonds = 0;
            lives = 3;

            use_diamonds = false;
            current_Direction = Direction.NONE;

            state = Normal_State.Instance;

            Winner_Event += Maze.Instance.GameWinner;
            Over_Event += Maze.Instance.GameOver;
        }

        // Draw player
        public override void Draw(Graphics g)
        {
            int size = 40;

            g.FillEllipse(
                Brushes.Yellow,
                Column * size,
                Row * size,
                size,
                size
            );

            g.DrawString(
                "C",
                new Font("Arial", 16, FontStyle.Bold),
                Brushes.Black,
                Column * size + 12,
                Row * size + 9
            );
        }

        // Heal player
        public void Heal()
        {
            energy = energy_max;
        }

        // Lose life
        public void Lose_Life()
        {
            lives--;

            if (lives <= 0)
            {
                if (Over_Event != null)
                    Over_Event();
            }
            else
            {
                Heal();
            }
        }

        // Lose energy
        public void Lose_Energy(int damage)
        {
            energy -= damage;

            if (energy <= 0)
                Lose_Life();
        }

        // Open door
        public void Open_Door(Entity entity)
        {
            if (entity is Item)
            {
                Item item = (Item)entity;

                if (item.Type == ItemType.Door)
                {
                    if (diamonds > 0 && use_diamonds == true)
                    {
                        diamonds--;

                        Maze.Instance.RemoveEntity(
                            entity.Row,
                            entity.Column
                        );
                    }
                }
            }
        }

        // Get movement velocity
        public Point Get_Velocity()
        {
            if (current_Direction == Direction.UP)
                return new Point(0, -1);

            if (current_Direction == Direction.DOWN)
                return new Point(0, 1);

            if (current_Direction == Direction.LEFT)
                return new Point(-1, 0);

            if (current_Direction == Direction.RIGHT)
                return new Point(1, 0);

            return new Point(0, 0);
        }

        // Check maze boundaries
        public bool Check_Maze_Bounds(
            int next_Row, int next_Column)
        {
            if (next_Row < 0 ||
                next_Row >= Maze.Instance.Rows)
                return false;

            if (next_Column < 0 ||
                next_Column >= Maze.Instance.Columns)
                return false;

            return true;
        }

        // Check if player can pass
        public bool Can_Pass_Through(Entity entity)
        {
            if (entity == null)
                return true;

            if (entity is Item)
            {
                Item item = (Item)entity;

                if (item.Type == ItemType.Wall)
                    return false;

                if (item.Type == ItemType.Door)
                {
                    Open_Door(entity);

                    if (Maze.Instance.Entity_Data[
                        entity.Row, entity.Column] != null)
                        return false;
                }
            }

            if (entity is Ghost)
            {
                Ghost ghost = (Ghost)entity;

                if (!ghost.IsVisible)
                    return true;
            }

            return true;
        }

        // Move player
        public void Move()
        {
            Point velocity = Get_Velocity();

            int next_Row = Row + velocity.Y;
            int next_Column = Column + velocity.X;

            if (!Check_Maze_Bounds(next_Row, next_Column))
                return;

            Entity entity = Maze.Instance.Entity_Data[
                next_Row, next_Column];

            if (!Can_Pass_Through(entity))
                return;

            // Check items
            if (entity is Item)
            {
                Item item = (Item)entity;

                if (item.Type == ItemType.Apple)
                {
                    state.Eat_Apple(this);

                    Maze.Instance.RemoveEntity(
                        next_Row, next_Column);
                }

                else if (item.Type == ItemType.Diamond)
                {
                    state.Take_Diamond(this);

                    Maze.Instance.RemoveEntity(
                        next_Row, next_Column);
                }

                else if (item.Type == ItemType.Award)
                {
                    if (Winner_Event != null)
                        Winner_Event();
                }
            }

            // Check ghost
            if (entity is Ghost)
            {
                Ghost ghost = (Ghost)entity;

                if (ghost.IsVisible)
                    state.Hit_Ghost(this);
            }

            // Lose 5 energy when moving
            Lose_Energy(5);

            // Update position
            Row = next_Row;
            Column = next_Column;
        }
    }
}
