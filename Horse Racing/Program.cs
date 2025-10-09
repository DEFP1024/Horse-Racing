using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    internal class Program
    {
        
        
 

        static void Main(string[] args)
        {
            Horse horse1 = new Horse("강풍마 (GANGPUNGMA)", 1.5);
            Horse horse2 = new Horse("마이티고 (MIGHTY GO)", 1.75);
            Horse horse3 = new Horse("블랙머스크 (BLACK MUSK)", 1.5);
            Horse horse4 = new Horse("어마어마 (EOMA EOMA)", 1.5);
            Horse horse5 = new Horse("나올스나이퍼 (NAOL SNIPER)", 2);
            Horse horse6 = new Horse("빈체로카발로 (VINCERO CAVALLO)", 1.25);
            Horse horse7 = new Horse("터프윈 (TOUGH WIN)", 1.75);
            Horse horse8 = new Horse("라온포레스트 (RAON FOREST)");

            RaceCourse<Horse>.horseList = new Queue<Horse>();

            RaceCourse<Horse>.horseList.Enqueue(horse1);
            RaceCourse<Horse>.horseList.Enqueue(horse2);
            RaceCourse<Horse>.horseList.Enqueue(horse3);
            RaceCourse<Horse>.horseList.Enqueue(horse4);
            RaceCourse<Horse>.horseList.Enqueue(horse5);
            RaceCourse<Horse>.horseList.Enqueue(horse6);
            RaceCourse<Horse>.horseList.Enqueue(horse7);
            RaceCourse<Horse>.horseList.Enqueue(horse8);

            Console.SetBufferSize(500, 500);
            Console.SetWindowSize(500, 500);
            Console.OutputEncoding = Encoding.UTF8;
            UI.Title();
        }
    }
}
