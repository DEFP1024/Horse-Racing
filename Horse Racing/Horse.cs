using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    internal class Horse
    {
        public readonly int _speed; // 말의 기본적인 스피드
        public string _condition;   // 말의 컨디션 컨디션에 따라 속도가 느려짐 
        Random rnd;                 // 말의 스피드와 컨디션을 랜덤으로 정하는 거
        public int _odds;           // 말의 배당률
    }
}
