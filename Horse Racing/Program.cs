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

            List<Horse> horses = new List<Horse>();
            horses.Add(new Horse("강풍마 (GANGPUNGMA)", 1.5));
            horses.Add(new Horse("마이티고 (MIGHTY GO)", 1.75));
            horses.Add(new Horse("블랙머스크 (BLACK MUSK)", 1.5));
            horses.Add(new Horse("어마어마 (EOMA EOMA)", 1.5));
            horses.Add(new Horse("나올스나이퍼 (NAOL SNIPER)", 2));
            horses.Add(new Horse("빈체로카발로 (VINCERO CAVALLO)", 1.25));
            horses.Add(new Horse("터프윈 (TOUGH WIN)", 1.75));
            horses.Add(new Horse("라온포레스트 (RAON FOREST)"));
            horses.Add(new Horse("테스트 (RAON FOREST)"));
            horses.Add(new Horse("테스트테스트 (RAON FOREST)"));

            RaceCourse<Horse>.horseList = new Queue<Horse>();

            EntryList<Horse>.Entry(horses);

            Console.SetBufferSize(500, 500);
            Console.SetWindowSize(500, 500);
            Console.OutputEncoding = Encoding.UTF8;
            UI.Title();
        }
    }
}
