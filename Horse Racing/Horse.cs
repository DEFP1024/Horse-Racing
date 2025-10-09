using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Horse_Racing
{

    enum Condition
    {
        AWFUL = 0,
        BAD = 25,
        NORMAL = 50,
        GOOD = 75,
        GREAT = 100,
    }
    internal class Horse
    {
        public readonly string _name;       // 말의 이름 정하고 수정불가능
        public readonly double _speed;      // 말의 기본적인 스피드
        public Condition _condition;        // 말의 컨디션 컨디션에 따라 속도가 느려짐 
        Random rnd;                         // 말의 스피드와 컨디션을 랜덤으로 정하는 거
        public double _odds;                // 말의 배당률
        static public int _horseCount = 0;
        public int _battingmoney;
        public double _runDistance = 1;
        public double conditionSpeed;
        public bool goalIn;

        // 말 생성시 값을 지정안하면 기본 스피드 1
        public Horse(string name,double speed = 1.00f, double odds = 2.0)
        {
            _name = name;
            _speed = speed;
            _horseCount++;
            _odds = odds;
        }

        public void RandomCondition()
        {
            rnd = new Random();
            int a = rnd.Next(0,101);
  

            if (a < 13)
            {
                _condition = Condition.AWFUL;
                conditionSpeed = 0.5;
            }


            else if(a > 12 && a < 38)
            {
                _condition = Condition.BAD;
                conditionSpeed = 0.75;
            }

            else if (a > 37 && a < 63)
            {
                _condition = Condition.NORMAL;
                conditionSpeed = 1;
            }

            else if (a > 62 && a < 88)
            {
                _condition = Condition.GOOD;
                conditionSpeed = 1.25;
            }

            else if (a > 87 && a <= 100)
            {
                _condition= Condition.GREAT;
                conditionSpeed = 1.5;
            }

        }

        public void RandomOdds()
        {
            rnd = new Random();
            double a = (double)(rnd.Next(1, 4));
            a += rnd.NextDouble() * (1 - 0.25) + 0.25;

            _odds = Math.Round(a, 2);
            Thread.Sleep(100);
        }
    }
}
