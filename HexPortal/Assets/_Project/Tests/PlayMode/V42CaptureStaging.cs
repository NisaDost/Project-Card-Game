using System.Collections;
using System.IO;
using System.Linq;
using HexPortal.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HexPortal.Game.Tests
{
    /// <summary>On demand: holds two states for an external capture_game_view (GUI review, v4.2). Each stage writes
    /// "v42stageN.ready" into Application.temporaryCachePath and holds. 1: mid-game HUD on A's turn (round 6+).
    /// 2: the same with a hand card selected by a simulated tap.</summary>
    public class V42CaptureStaging
    {
        const float HoldSeconds = 25f;

        [UnityTest, Explicit("Holds UI states for manual captures; run on demand")]
        public IEnumerator V42_Stages()
        {
            if (GameApp.Instance == null) GameApp.Create();
            yield return null;
            var m = GameApp.Instance.Match;
            if (m.HasMatch) m.Close();
            string dir = Application.temporaryCachePath;
            foreach (var f in Directory.GetFiles(dir, "v42stage*.ready")) File.Delete(f);

            foreach (ulong seed in new ulong[] { 2, 5, 9, 13 })
                if (UiInputSuiteTests.FastForward(seed, v => v.Round >= 6 && v.OwnUnits.Count >= 3
                        && GameApp.Instance.Match.Legal.Any(c => c is PlayCardCommand || c is DeployCommand))) break;
            yield return new WaitForSecondsRealtime(1.2f);
            yield return Hold(dir, 1);

            var card = m.Legal.OfType<PlayCardCommand>().Select(c => c.CardId)
                .Concat(m.Legal.OfType<DeployCommand>().Select(c => c.CardId)).FirstOrDefault();
            using (var drv = new PointerDriver())
            {
                yield return drv.TapElement(GameApp.Instance.Ui.CardElement(card));
                yield return new WaitForSecondsRealtime(0.6f);
                yield return Hold(dir, 2);
            }
            m.Close();
        }

        static IEnumerator Hold(string dir, int stage)
        {
            yield return null;
            File.WriteAllText(Path.Combine(dir, "v42stage" + stage + ".ready"), stage.ToString());
            yield return new WaitForSecondsRealtime(HoldSeconds);
        }
    }
}
