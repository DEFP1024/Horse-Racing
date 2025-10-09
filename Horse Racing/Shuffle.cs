using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    static class Shuffle <T> where T : Horse
    {
        static public List<T> ListShuffle(List<T> list)
        {
            Random random = new Random();
            var shuffled = list.OrderBy(_ => random.Next()).ToList();

            return shuffled;
        }
    }
}
