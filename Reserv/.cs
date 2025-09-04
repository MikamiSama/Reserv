using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reserv
{
    class Program
    {
        static void Main(string[] args)
        {
            Reservoir r1 = new Reservoir(100);
            Reservoir r2 = new Reservoir(200, "Steel");
            Reservoir r3 = new Reservoir(150, "Plastic", true);

            Console.WriteLine($"R1: volume={r1.Volume}, material={r1.Material}, filled={r1.IsFilled}, current={r1.CurrentVolume}");
            Console.WriteLine($"R2: volume={r2.Volume}, material={r2.Material}, filled={r2.IsFilled}, current={r2.CurrentVolume}");
            Console.WriteLine($"R3: volume={r3.Volume}, material={r3.Material}, filled={r3.IsFilled}, current={r3.CurrentVolume}");

            r1.Fill(50);
            Console.WriteLine($"R1 after Fill(50): current={r1.CurrentVolume}, filled={r1.IsFilled}");

            r1.Fill(70);
            Console.WriteLine($"R1 after Fill(70): current={r1.CurrentVolume}, filled={r1.IsFilled}");

            r1.Empty(30);
            Console.WriteLine($"R1 after Empty(30): current={r1.CurrentVolume}, filled={r1.IsFilled}");

            r2.FillToTop();
            Console.WriteLine($"R2 after FillToTop: current={r2.CurrentVolume}, filled={r2.IsFilled}");

            r3.EmptyAll();
            Console.WriteLine($"R3 after EmptyAll: current={r3.CurrentVolume}, filled={r3.IsFilled}");
        }
    }
}

