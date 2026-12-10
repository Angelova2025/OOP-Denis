using System;
using System.Collections.Generic;
using System.Text;

namespace Task3 
{
    class Coin : IReward
    {
        public int GetPoints() 
        {
            return 5;
        }
    }
}
