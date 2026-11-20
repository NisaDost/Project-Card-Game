using System;
using System.Diagnostics;
using System.IO;
using HexPortal.Core;

namespace HexPortal.Sim
{
    /// <summary>AI-vs-AI batch simulator (M5b).
    /// Usage: Sim [--games N] [--seed S] [--a normal|easy] [--b normal|easy] [--first a|b] [--swap] [--parallel] [--json path] [--tower-health H] [--bearer-only-portal] [--bearer-move M]
    /// "a" and "b" are two AI configurations; --first chooses which one sits on seat A (A moves first, S-01); --swap plays
    /// every seed twice with the configurations on both seats (each keeps its own Rng); it cannot be combined with --first.
    /// Game i uses match seed S × 1,000,000 + i + 1, so --games is at most 1,000,000 and --seed at most
    /// SimOptions.MaxSeed (no overflow, no overlap between seeds).</summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            var o = new SimOptions();
            string json = null;
            try
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string Next() => i + 1 < args.Length ? args[++i] : throw new ArgumentException(args[i] + " needs a value");
                    switch (args[i])
                    {
                        case "--games": o.Games = int.Parse(Next()); break;
                        case "--seed": o.Seed = ulong.Parse(Next()); break;
                        case "--a": o.LevelA = Level(Next()); break;
                        case "--b": o.LevelB = Level(Next()); break;
                        case "--first": o.FirstIsA = First(Next()); o.FirstSet = true; break;
                        case "--swap": o.Swap = true; break;
                        case "--parallel": o.Parallel = true; break;
                        case "--json": json = Next(); break;
                        case "--tower-health": o.TowerHealth = int.Parse(Next()); break; // tuning study only
                        case "--bearer-only-portal": HexPortal.Core.Movement.StudyBearerOnlyPortal = true; break; // study only: non-Bearers cannot stop on the Portal
                        case "--bearer-move": typeof(HexPortal.Core.Data.UnitDef).GetField("Move").SetValue(HexPortal.Core.Data.Catalog.PortalBearer, int.Parse(Next())); break; // study only: overrides Catalog Bearer Move in this process
                        default: throw new ArgumentException("Unknown argument " + args[i]);
                    }
                }
                o.Validate();
            }
            catch (Exception e) when (e is ArgumentException || e is FormatException || e is OverflowException)
            {
                Console.Error.WriteLine(e.Message);
                Console.Error.WriteLine("Usage: Sim [--games N] [--seed S] [--a normal|easy] [--b normal|easy] [--first a|b] [--swap] [--parallel] [--json path] [--tower-health H] [--bearer-only-portal] [--bearer-move M]");
                return 1;
            }

            Console.WriteLine("HexPortal Sim: " + o);
            var wall = Stopwatch.StartNew();
            var games = SimReport.Run(o);
            wall.Stop();
            var report = SimReport.Build(o, games, true, wall.Elapsed.TotalSeconds);
            Console.Write(SimReport.Text(report));
            if (json != null)
            {
                var dir = Path.GetDirectoryName(Path.GetFullPath(json));
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(json, SimReport.Json(report));
                Console.WriteLine("JSON: " + Path.GetFullPath(json));
            }
            return 0;
        }

        static AiLevel Level(string s) =>
            s == "normal" ? AiLevel.Normal : s == "easy" ? AiLevel.Easy : throw new ArgumentException("level must be normal or easy: " + s);

        static bool First(string s) => s == "a" ? true : s == "b" ? false : throw new ArgumentException("--first must be a or b: " + s);
    }
}
