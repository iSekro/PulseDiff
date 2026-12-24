using System;
using System.Linq;
using System.Collections.Generic;
using PulseDiff;
class Tests {
    static void Check(bool ok, string name) {
        if (!ok) throw new Exception(name);
        Console.WriteLine("PASS  " + name);
    }
    static void Main() {
        var a = new List<Reading>{new Reading("Browser", 30, 1),new Reading("browser", 40, 2),new Reading("Game", 80, 5)};
        var b = new List<Reading>{new Reading("Browser", 90, 2),new Reading("=unsafe", 5, 1)};
        var rows = Meter.Compare(a,b);
        Check(rows.Count == 3 && rows[1].Before.Count == 2, "case-insensitive grouping");
        Check(rows[0].Delta == -80 && rows[0].After.Count == 0, "closed app and absolute sorting");
        Check(rows[1].Delta == 20 && rows[1].CpuDelta == -1, "memory and CPU changes");
        Check(rows[2].Before.Count == 0 && rows[2].Delta == 5, "new app");
        Check(Meter.Csv(rows).Contains("'=unsafe"), "CSV formula guard");
        Check(Meter.Compare(b,b).All(x => x.Delta == 0), "identical samples");
        Check(Meter.Capture().Any(x => x.Ram > 0 && x.Cpu >= 0), "Windows live sample");
    }
}
