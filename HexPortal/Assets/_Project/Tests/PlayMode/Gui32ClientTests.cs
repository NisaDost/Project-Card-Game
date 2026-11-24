using System.Collections;
using System.Linq;
using HexPortal.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace HexPortal.Game.Tests
{
    /// <summary>GUI 3.2: the UX-11 detail panel has one fixed size for a unit, a tower and a card, its 3D preview model
    /// fits inside the panel, unit tags never overlap, and the developer overlay follows the Settings toggle.</summary>
    public class Gui32ClientTests
    {
        static GameApp App()
        {
            if (GameApp.Instance == null) GameApp.Create();
            return GameApp.Instance;
        }

        static bool Inside(Rect inner, Rect outer) =>
            inner.xMin >= outer.xMin - 0.5f && inner.yMin >= outer.yMin - 0.5f && inner.xMax <= outer.xMax + 0.5f && inner.yMax <= outer.yMax + 0.5f;

        [UnityTest]
        public IEnumerator UX11_DetailPanelFixedSizeAndPreviewFits()
        {
            var app = App();
            yield return null;
            var m = app.Match;
            bool found = false;
            for (ulong seed = 3; seed <= 12 && !found; seed++)
                found = UiInputSuiteTests.FastForward(seed, v => v.OwnUnits.Count > 0 && v.OwnTowerPos.HasValue && v.Hand.Count > 0);
            if (!found) Assert.Ignore("no suitable state");
            yield return null;
            var ui = app.Ui;
            var panel = ui.InfoPanelElement;
            var sizes = new System.Collections.Generic.List<Vector2>();

            ui.TapCell(m.View.OwnUnits[0].Pos);
            yield return null; yield return null;
            Assert.That(ui.InfoOpen, Is.True, "unit detail");
            Assert.That(ui.DetailModel.Showing, Is.True, "unit model shown");
            Assert.That(ui.DetailModel.ModelFitsView(), Is.True, "unit model fits the preview");
            Assert.That(Inside(ui.InfoPreviewElement.worldBound, panel.worldBound), Is.True, "preview inside the panel");
            sizes.Add(panel.worldBound.size);

            ui.TapCell(m.View.OwnTowerPos.Value);
            yield return null; yield return null;
            if (!ui.InfoOpen) { ui.TapCell(m.View.OwnTowerPos.Value); yield return null; yield return null; } // first tap may only drop the selection
            Assert.That(ui.InfoOpen, Is.True, "tower detail");
            Assert.That(ui.DetailModel.Showing && ui.DetailModel.ModelFitsView(), Is.True, "tall tower model fits the preview");
            sizes.Add(panel.worldBound.size);

            var card = m.View.Hand.First();
            ui.TapCard(card.Id);
            yield return null; yield return null;
            Assert.That(ui.InfoOpen, Is.True, "card detail");
            Assert.That(ui.DetailModel.ModelFitsView(), Is.True);
            Assert.That(Inside(ui.InfoPreviewElement.worldBound, panel.worldBound), Is.True);
            sizes.Add(panel.worldBound.size);

            foreach (var s in sizes)
            {
                Assert.That(s.x, Is.EqualTo(sizes[0].x).Within(0.5f), "fixed width");
                Assert.That(s.y, Is.EqualTo(sizes[0].y).Within(0.5f), "fixed height");
            }
            m.Close();
        }

        /// <summary>Tags of adjacent units are nudged apart: no two shown tags overlap, over many AI states.</summary>
        [UnityTest]
        public IEnumerator Tags_NeverOverlap()
        {
            var app = App();
            yield return null;
            var m = app.Match;
            m.NewAiMatch(7, PlayerId.A, AiLevel.Normal, timer: false);
            int checkedStates = 0;
            for (int i = 0; i < 600 && !m.IsOver; i++)
            {
                if (m.AiToAct) m.StepAi();
                else
                {
                    var legal = m.Legal;
                    var cmd = legal.FirstOrDefault(c => c is FinishSetupCommand) ?? legal.FirstOrDefault(c => c is DrawCommand)
                              ?? legal.FirstOrDefault(c => c is DeployCommand) ?? legal.FirstOrDefault(c => c is MoveCommand && i % 3 > 0)
                              ?? legal.FirstOrDefault(c => c is EndTurnCommand) ?? legal[0];
                    m.Apply(cmd);
                }
                if (i % 5 == 0 && m.View.Phase == GamePhase.Playing)
                {
                    yield return null; yield return null;
                    if (!app.Units.BarsHidden) { Assert.That(app.Units.OverlappingTagPairs(), Is.EqualTo(0), "step " + i); checkedStates++; }
                }
            }
            Assert.That(checkedStates, Is.GreaterThan(10));
            m.Close();
        }

        /// <summary>On demand: mid-game state with an own unit selected and the detail panel open, held for a capture.</summary>
        [UnityTest, Explicit("Holds a UI state for manual captures; run on demand")]
        public IEnumerator Gui32_CaptureStage()
        {
            var app = App();
            yield return null;
            foreach (ulong seed in new ulong[] { 2, 5, 9, 13 })
                if (UiInputSuiteTests.FastForward(seed, v => v.Round >= 5 && v.OwnUnits.Count >= 3)) break;
            yield return new WaitForSecondsRealtime(1f);
            var u = app.Match.View.OwnUnits.OrderByDescending(x => x.BuffId != null).First();
            app.Ui.TapCell(u.Pos);
            System.IO.File.WriteAllText(System.IO.Path.Combine(Application.temporaryCachePath, "gui32.ready"), "1");
            yield return new WaitForSecondsRealtime(40f);
            app.Match.Close();
        }

        [UnityTest]
        public IEnumerator DevOverlay_FollowsSettingsToggle()
        {
            var app = App();
            yield return null;
            bool was = GameUi.DevInfoOn;
            var label = app.Ui.Root.Q<Label>("err-counter");
            GameUi.DevInfoOn = false;
            yield return null;
            Assert.That(label.style.display.value, Is.EqualTo(DisplayStyle.None), "players never see it");
            GameUi.DevInfoOn = true;
            yield return null;
            Assert.That(label.style.display.value, Is.EqualTo(DisplayStyle.Flex));
            GameUi.DevInfoOn = was;
        }
    }
}
