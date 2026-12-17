using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMaze
{
    public class Super_State : IState
    {
        private static Super_State instance =
            new Super_State();

        private Super_State()
        {
        }

        public static Super_State Instance
        {
            get { return instance; }
        }

        public void Eat_Apple(Player player)
        {
            player.Heal();
        }

        public void Take_Diamond(Player player)
        {
            player.Diamonds += 2;
        }

        public void Hit_Ghost(Player player)
        {
            player.State = Normal_State.Instance;
        }
    }
}
