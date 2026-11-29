using System.IO;
using System.Text;
using FlameBlame.Core;
using FlameBlame.Fire;
using UnityEditor;
using UnityEngine;

namespace FlameBlame.EditorTools
{
    /// Batch/menu measurement: seconds to douse a freshly lit node with steady hits (60 fps, same maths as JetController + FireSystem).
    public static class ExtinguishMeasure
    {
        const float WaterPerSecond = 1f, Dt = 1f / 60f, FreshBurn = 0f;
        static readonly string[] Names = { "Fabric", "Wood", "Paper", "Metal" };

        [MenuItem("Tools/FlameBlame/Measure Extinguish Time")]
        public static void Run()
        {
            var sb = new StringBuilder("profile | pressure | fresh(s) | after 8s burning(s)\n");
            foreach (string n in Names)
            foreach (float p in new[] { 1f, 0.6f })
            {
                var prof = AssetDatabase.LoadAssetAtPath<FireMaterialProfile>("Assets/_Project/Settings/Fire/Scenario_FireProfile_" + n + ".asset");
                sb.AppendLine($"{n} | {p:F1} | {Douse(prof, p, 0f):F2} | {Douse(prof, p, 8f):F2}");
            }
            Directory.CreateDirectory("Captures/Calibration");
            File.WriteAllText("Captures/Calibration/extinguish_times.txt", sb.ToString());
            Debug.Log(sb.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        static float Douse(FireMaterialProfile prof, float pressure, float burnFirst)
        {
            var sys = new FireSystem(new GameEvents());
            var node = new FireNode(prof, Vector3.zero);
            sys.Register(node);
            if (!sys.Ignite(node)) return -1f;
            for (float t = 0f; t < burnFirst; t += Dt) sys.Tick(Dt);
            for (float t = 0f; t < 120f; t += Dt)
            {
                sys.ApplyWater(node, WaterPerSecond * pressure * Dt);
                sys.Tick(Dt);
                if (node.Doused) return t + Dt;
            }
            return 120f;
        }
    }
}
