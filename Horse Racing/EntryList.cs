using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    static class EntryList <T> where T : Horse
    {
        static public void Entry(List<T> list)
        {
            var _entrylist = Shuffle<T>.ListShuffle(list);

            foreach (var _horses in _entrylist)
            {
                RaceCourse<Horse>.horseList.Enqueue(_horses);

                if (RaceCourse<Horse>.horseList.Count == 8)
                {
                    break;
                }
            }
        }
        
    }
}
