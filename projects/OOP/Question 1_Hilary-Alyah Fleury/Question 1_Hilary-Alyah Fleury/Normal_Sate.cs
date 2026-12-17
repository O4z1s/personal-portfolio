using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMaze
{
    public class Normal_State : IState
    {
        private static Normal_State instance =
            new Normal_State();

        private Normal_State()
        {
        }

        public static Normal_State Instance
        {
            get { return instance; }
        }

        public void Eat_Apple(Player player)
        {
            player.Heal();

            player.State = Super_State.Instance;
        }

        public void Take_Diamond(Player player)
        {
            player.Diamonds++;
        }

        public void Hit_Ghost(Player player)
        {
            Random random = new Random();

            int damage = random.Next(20, 31);

            player.Lose_Energy(damage);
        }
    }
}
