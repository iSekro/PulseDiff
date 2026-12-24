using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Globalization;
using System.Text;

namespace PulseDiff {
    public sealed class Reading {
        public string Name;
        public int Count;
        public double Ram, Cpu;
        public Reading(string name, double ram, double cpu, int count = 1) {
            Name = name;
            Ram = ram;
            Cpu = cpu;
            Count = count;
        }
    }

    public sealed class Change {
        public Reading Before, After;
        public double Delta { get { return After.Ram - Before.Ram; } }
        public double CpuDelta { get { return After.Cpu - Before.Cpu; } }
    }

    public static class Meter {
        public static List<Reading> Group(IEnumerable<Reading> input) {
            return input.GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
                .Select(g => new Reading(g.Key, g.Sum(x => x.Ram), g.Sum(x => x.Cpu), g.Sum(x => x.Count))).ToList();
        }

        public static List<Change> Compare(List<Reading> a, List<Reading> b) {
            var left = Group(a).ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);
            var right = Group(b).ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);
            return left.Keys.Union(right.Keys, StringComparer.OrdinalIgnoreCase).Select(name => new Change {
                Before = left.ContainsKey(name) ? left[name] : new Reading(name, 0, 0, 0),
                After = right.ContainsKey(name) ? right[name] : new Reading(name, 0, 0, 0)
            }).OrderByDescending(x => Math.Abs(x.Delta)).ThenBy(x => x.After.Name).ToList();
        }

        // Start time distinguishes reused PIDs. Only processes present at both ends have a CPU delta.
        sealed class Point {
            internal string Name;
            internal double Cpu, Ram, Time;
        }
        static Dictionary<Tuple<int,long>,Point> Sample(Stopwatch clock) {
            var result = new Dictionary<Tuple<int,long>,Point>();
            foreach (var p in Process.GetProcesses()) using (p) {
                try {
                    if (p.Id == 0) continue;
                    var key = Tuple.Create(p.Id, p.StartTime.ToUniversalTime().Ticks);
                    result[key] = new Point { Name = p.ProcessName, Cpu = p.TotalProcessorTime.TotalSeconds,
                        Time = clock.Elapsed.TotalSeconds, Ram = p.WorkingSet64 / 1048576.0 };
                } catch (System.ComponentModel.Win32Exception) { continue; }
                  catch (InvalidOperationException) { continue; }
                  catch (NotSupportedException) { continue; }
            }
            return result;
        }

        public static List<Reading> Capture() {
            var clock = Stopwatch.StartNew();
            var start = Sample(clock);
            Thread.Sleep(2000);
            var end = Sample(clock);
            var rows = new List<Reading>();
            foreach (var pair in end) {
                Point first;
                var last = pair.Value;
                if (!start.TryGetValue(pair.Key, out first) || last.Time <= first.Time) continue;
                double percent = 100 * (last.Cpu - first.Cpu) / (last.Time - first.Time) / Environment.ProcessorCount;
                rows.Add(new Reading(last.Name, last.Ram, Math.Max(0, percent)));
            }
            if (rows.Count == 0) throw new InvalidOperationException("Sin procesos accesibles.");
            return Group(rows);
        }

        public static string Csv(IEnumerable<Change> changes) {
            var data = new StringBuilder("App,Processes_A,Processes_B,MiB_A,MiB_B,Delta_MiB,CPU_A_pct,CPU_B_pct,Delta_pp\r\n");
            foreach (var c in changes) {
                string name = c.After.Name;
                if ("=+-@".Contains(name.TrimStart().FirstOrDefault()) || name != name.TrimStart()) name = "'" + name;
                data.AppendFormat(CultureInfo.InvariantCulture,
                    "\"{0}\",{1},{2},{3:F2},{4:F2},{5:F2},{6:F2},{7:F2},{8:F2}\r\n",
                    name.Replace("\"", "\"\""), c.Before.Count, c.After.Count, c.Before.Ram, c.After.Ram,
                    c.Delta, c.Before.Cpu, c.After.Cpu, c.CpuDelta);
            }
            return data.ToString();
        }
    }
}
