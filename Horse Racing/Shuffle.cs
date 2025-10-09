using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    static class Shuffle <T> where T : Horse
    {
        // 말들의 순서를 랜덤으로 섞기
        static public List<T> ListShuffle(List<T> list)
        {
            Random random = new Random();
            var shuffled = list.OrderBy(_ => random.Next()).ToList();

            return shuffled;
        }
    }
}
