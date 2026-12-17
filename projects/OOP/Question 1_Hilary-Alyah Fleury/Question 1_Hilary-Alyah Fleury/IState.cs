using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMaze
{
    public interface IState
    {
        void Eat_Apple(Player player);

        void Take_Diamond(Player player);

        void Hit_Ghost(Player player);
    }
}
