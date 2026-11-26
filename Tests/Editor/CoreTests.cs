using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ArchNet.Core.Tests
{
    public class JsonStorageTests
    {
        [Serializable]
        class Data { public int level; public string name; }

        string _root;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ArchNetCoreTests", Guid.NewGuid().ToString("N"));
            JsonStorage.RootOverride = _root;
        }

        [TearDown]
        public void TearDown()
        {
            JsonStorage.RootOverride = null;
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        [Test]
        public void SavesAndLoadsBack()
        {
            JsonStorage.Save("saves/slot1.json", new Data { level = 3, name = "Ada" });

            Assert.IsTrue(JsonStorage.TryLoad("saves/slot1.json", out Data loaded));
            Assert.AreEqual(3, loaded.level);
            Assert.AreEqual("Ada", loaded.name);
        }

        [Test]
        public void FallsBackToThePreviousVersionWhenTheFileIsBroken()
        {
            JsonStorage.Save("slot.json", new Data { level = 1 });
            JsonStorage.Save("slot.json", new Data { level = 2 });
            File.WriteAllText(JsonStorage.FullPath("slot.json"), "{ broken");
            LogAssert.Expect(LogType.Warning, new Regex("Could not read"));

            Assert.IsTrue(JsonStorage.TryLoad("slot.json", out Data loaded));
            Assert.AreEqual(1, loaded.level);
        }

        [Test]
        public void ReturnsTheFallbackWhenNothingIsSaved()
        {
            Data fallback = new Data { level = 9 };
            Assert.AreSame(fallback, JsonStorage.Load("missing.json", fallback));
        }

        [Test]
        public void RefusesPathsOutsideTheSaveFolder()
        {
            Assert.Throws<ArgumentException>(() => JsonStorage.Save("../outside.json", new Data()));
            Assert.Throws<ArgumentException>(() => JsonStorage.Save("", new Data()));
        }

        [Test]
        public void DeleteRemovesTheFileAndItsBackup()
        {
            JsonStorage.Save("slot.json", new Data());
            JsonStorage.Save("slot.json", new Data());
            JsonStorage.Delete("slot.json");

            Assert.IsFalse(JsonStorage.Exists("slot.json"));
            Assert.IsFalse(File.Exists(JsonStorage.FullPath("slot.json") + ".bak"));
        }
    }

    public class ServicesTests
    {
        class CreditService { }
        class GameCredits : CreditService { }

        [SetUp]
        public void SetUp() => Services.Reset();

        [TearDown]
        public void TearDown() => Services.Reset();

        [Test]
        public void FindsAServiceByItsParentClass()
        {
            var credits = new GameCredits();
            Services.Register(credits);

            Assert.AreSame(credits, Services.Get<CreditService>());
            Assert.AreSame(credits, Services.Get<GameCredits>());
        }

        [Test]
        public void KeepsTheFirstCopyRegistered()
        {
            var first = new GameCredits();
            Services.Register(first);
            LogAssert.Expect(LogType.Warning, new Regex("already running"));

            Assert.IsFalse(Services.Register(new GameCredits()));
            Assert.AreSame(first, Services.Get<CreditService>());
        }

        class OtherCredits : CreditService { }

        [Test]
        public void ASecondServiceSharingAParentClassDoesNotTakeItOver()
        {
            var first = new GameCredits();
            var second = new OtherCredits();
            Services.Register(first);
            LogAssert.Expect(LogType.Warning, new Regex("are both a CreditService"));

            Assert.IsTrue(Services.Register(second));
            Assert.AreSame(first, Services.Get<CreditService>());
            Assert.AreSame(second, Services.Get<OtherCredits>());
        }

        [Test]
        public void UnregisterRemovesEveryEntry()
        {
            var credits = new GameCredits();
            Services.Register(credits);
            Services.Unregister(credits);

            Assert.IsFalse(Services.TryGet(out CreditService _));
            Assert.Throws<InvalidOperationException>(() => Services.Get<GameCredits>());
        }
    }

    public class EventBusTests
    {
        struct Saved { public int slot; }

        [SetUp]
        public void SetUp() => EventBus.Reset();

        [TearDown]
        public void TearDown() => EventBus.Reset();

        [Test]
        public void DeliversToSubscribersUntilTheyUnsubscribe()
        {
            int received = 0;
            void OnSaved(Saved message) => received += message.slot;
            EventBus.Subscribe<Saved>(OnSaved);

            EventBus.Publish(new Saved { slot = 2 });
            EventBus.Unsubscribe<Saved>(OnSaved);
            EventBus.Publish(new Saved { slot = 5 });

            Assert.AreEqual(2, received);
        }

        [Test]
        public void AFailingHandlerDoesNotStopTheOthers()
        {
            bool secondCalled = false;
            EventBus.Subscribe<Saved>(_ => throw new InvalidOperationException("boom"));
            EventBus.Subscribe<Saved>(_ => secondCalled = true);
            LogAssert.Expect(LogType.Exception, new Regex("boom"));

            EventBus.Publish(new Saved());

            Assert.IsTrue(secondCalled);
        }
    }
}
