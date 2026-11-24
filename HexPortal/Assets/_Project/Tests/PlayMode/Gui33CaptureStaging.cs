using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HexPortal.Game.Tests
{
    /// <summary>GUI 3.3 on demand: holds a mid-game state with the Market drawer open, then the pause menu, for captures.
    /// A file "gui33.ready" in temporaryCachePath holds the current stage name.</summary>
    public class Gui33CaptureStaging
    {
        [UnityTest, Explicit("Holds UI states for manual captures; run on demand")]
        public IEnumerator Gui33_CaptureStage()
        {
            if (GameApp.Instance == null) GameApp.Create();
            yield return null;
            var app = GameApp.Instance;
            foreach (ulong seed in new ulong[] { 7, 8, 9 })
                if (UiInputSuiteTests.FastForward(seed, v => v.Round >= 3 && v.Hand.Count < HexPortal.Core.Data.Catalog.HandLimit, true, 4000, true)) break;
            yield return new WaitForSecondsRealtime(1f);
            string ready = System.IO.Path.Combine(Application.temporaryCachePath, "gui33.ready");
            app.Ui.OpenMarket();
            System.IO.File.WriteAllText(ready, "market");
            yield return new WaitForSecondsRealtime(25f);
            app.Ui.CloseMarket();
            app.Ui.OpenPause();
            System.IO.File.WriteAllText(ready, "pause");
            yield return new WaitForSecondsRealtime(25f);
            app.Ui.ClosePause();
            System.IO.File.Delete(ready);
            app.Match.Close();
        }
    }
}
