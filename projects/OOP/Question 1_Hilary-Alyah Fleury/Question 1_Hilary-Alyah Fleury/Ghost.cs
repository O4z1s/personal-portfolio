using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMaze
{
    public class Ghost : Entity
    {
        public bool IsVisible { get; set; }

        public Ghost(int row, int column)
            : base(row, column)
        {
            IsVisible = true;
        }

        public override void Draw(Graphics g)
        {
            if (IsVisible)
            {
                int size = 40;

                g.FillEllipse(
                    Brushes.Purple,
                    Column * size,
                    Row * size,
                    size,
                    size
                );
            }
        }

        public void Hide()
        {
            IsVisible = false;
        }

        public void Show()
        {
            IsVisible = true;
        }
    }
}
