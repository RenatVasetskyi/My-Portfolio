using System;
using System.Collections;
using System.Linq;
using Architecture.States;
using Architecture.States.Interfaces;
using Game.BridgeConstruction;
using Game.Character;
using Game.Character.AI;
using Game.Levels;
using NUnit.Framework;
using UI.Base;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Zenject;
using Object = UnityEngine.Object;

namespace Tests
{
    /// <summary>
    ///     Plays the real game from the Boot scene: Addressables, both containers and physics. Any exception or error
    ///     log on the way fails the test on its own.
    /// </summary>
    [TestFixture]
    public class RaceTests
    {
        private const float Timeout = 30f;

        [UnitySetUp]
        public IEnumerator Boot()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Boot.unity");
            yield return new EnterPlayMode();
            yield return WaitFor(() => IsBuilt("MainMenu"), "the main menu");
        }

        [UnityTearDown]
        public IEnumerator Quit()
        {
            Time.timeScale = 1f;
            yield return new ExitPlayMode();
        }

        [UnityTest]
        public IEnumerator Bot_LeftAlone_BuildsBothBridgesAndWins()
        {
            Time.timeScale = 5f;
            Enter<LoadGameState>();
            yield return WaitFor(() => IsBuilt("Game"), "the race to load");

            Bot bot = Object.FindFirstObjectByType<Bot>();
            bool lost = false;
            Object.FindFirstObjectByType<Finish>().OnLose += () => lost = true;

            yield return WaitFor(() => bot.HasTiles, "the bot to pick up a tile");
            yield return WaitFor(() => lost, "the bot to finish");

            Assert.That(CountBuiltSlots(), Is.EqualTo(Object.FindObjectsByType<BridgeTileSlot>
                (FindObjectsSortMode.None).Length));
        }

        [UnityTest]
        public IEnumerator LeavingWhileTheRaceLoads_CancelsIt()
        {
            Enter<LoadGameState>();
            yield return null;
            Enter<LoadMainMenuState>();
            yield return WaitFor(() => IsBuilt("MainMenu"), "the main menu");
            yield return new WaitForSecondsRealtime(1f);

            Assert.That(Object.FindFirstObjectByType<Player>(), Is.Null);
            Assert.That(Object.FindObjectsByType<LoadingCurtain>(FindObjectsInactive.Include, FindObjectsSortMode.None),
                Has.Length.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator SwitchingScenesBackAndForth_KeepsOneCurtainAndReloadsEverything()
        {
            for (int i = 0; i < 3; i++)
            {
                Enter<LoadGameState>();
                yield return WaitFor(() => IsBuilt("Game"), "the race to load");
                Assert.That(Object.FindFirstObjectByType<Bot>(), Is.Not.Null);

                Enter<LoadMainMenuState>();
                yield return WaitFor(() => IsBuilt("MainMenu"), "the main menu");
                Assert.That(Object.FindFirstObjectByType<Bot>(), Is.Null);
            }

            Assert.That(Object.FindObjectsByType<LoadingCurtain>(FindObjectsInactive.Include, FindObjectsSortMode.None),
                Has.Length.EqualTo(1));
        }

        private static void Enter<TState>() where TState : class, IState
        {
            ProjectContext.Instance.Container.Resolve<IStateMachine>().Enter<TState>();
        }

        // The curtain fades out only after the scene has been built, and is switched off at the end of the fade.
        private static bool IsBuilt(string scene)
        {
            LoadingCurtain curtain = Object.FindFirstObjectByType<LoadingCurtain>(FindObjectsInactive.Include);

            return SceneManager.GetActiveScene().name == scene && curtain != null && !curtain.gameObject.activeSelf;
        }

        private static int CountBuiltSlots()
        {
            return Object.FindObjectsByType<BridgeTileSlot>(FindObjectsSortMode.None)
                .Count(slot => slot.GetComponentInChildren<MeshRenderer>().enabled);
        }

        private static IEnumerator WaitFor(Func<bool> condition, string what)
        {
            float deadline = Time.realtimeSinceStartup + Timeout;

            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), $"Timed out waiting for {what}.");
                yield return null;
            }
        }
    }
}
