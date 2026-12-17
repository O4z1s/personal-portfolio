using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMaze
{
    public class Item : Entity
    {
        public string ImageFile { get; set; }

        public ItemType Type { get; set; }

        public Item(int row, int column, ItemType type)
            : base(row, column)
        {
            Type = type;
            ImageFile = "";
        }

        public override void Draw(Graphics g)
        {
            int size = 40;

            if (Type == ItemType.Apple)
                g.FillEllipse(Brushes.Red,
                    Column * size, Row * size, size, size);

            if (Type == ItemType.Diamond)
                g.FillRectangle(Brushes.Blue,
                    Column * size, Row * size, size, size);

            if (Type == ItemType.Door)
                g.FillRectangle(Brushes.Brown,
                    Column * size, Row * size, size, size);

            if (Type == ItemType.Wall)
                g.FillRectangle(Brushes.Black,
                    Column * size, Row * size, size, size);

            if (Type == ItemType.Award)
                g.FillEllipse(Brushes.Gold,
                    Column * size, Row * size, size, size);
        }
    }
}
