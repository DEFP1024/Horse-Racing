using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    static class RaceCourse <T> where T : Horse
    {
        static public int _raceSize;           // 경기자 크기
        static public Queue<T> horseList; // 경기에 참여할 말들의 리스트
        static public Queue<T> goalHorse;
    }
}
