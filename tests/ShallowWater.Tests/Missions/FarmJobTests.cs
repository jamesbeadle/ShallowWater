using System;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Farmyard;
using ShallowWater.Game.Missions;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Wildlife;

namespace ShallowWater.Tests
{
    public sealed class FarmJobTests
    {
        private const int Seed = 7;
        private const int Rooks = 3;
        private const int FirstPlace = 0;
        private const int LastPlace = Rooks - 1;
        private static readonly int[] TwoShot = { FirstPlace, LastPlace };

        [Test]
        public void StartsWithNothingShot()
        {
            var job = new FarmJob(Yard());
            var progress = job.Progress;
            Assert.That(progress.Stage, Is.EqualTo(FarmJobStage.NotYetAsked));
            Assert.That(progress.ShotPlaces, Is.Empty);
        }

        [Test]
        public void RemembersWhichAreShot()
        {
            var flock = Yard();
            var job = new FarmJob(flock);
            job.Spoken();
            Shoot(flock, job, LastPlace);
            var progress = job.Progress;
            Assert.That(progress.Stage, Is.EqualTo(FarmJobStage.Culling));
            Assert.That(progress.ShotPlaces, Is.EqualTo(new[] { LastPlace }));
        }

        [Test]
        public void ResumesWithTheShotGone()
        {
            var flock = Yard();
            var job = FarmJob.Resumed(flock, new FarmJobProgress(FarmJobStage.Culling, TwoShot));
            var cull = job.Cull;
            Assert.That(job.IsCulling, Is.True);
            Assert.That(cull.Killed, Is.EqualTo(TwoShot.Length));
            Assert.That(flock.Alive.Count(), Is.EqualTo(Rooks - TwoShot.Length));
        }

        [Test]
        public void ResumedJobCanBeFinished()
        {
            var flock = Yard();
            var job = FarmJob.Resumed(flock, new FarmJobProgress(FarmJobStage.Culling, TwoShot));
            var left = flock.Alive.Single();
            left.Kill();
            job.Killed(left);
            Assert.That(job.Stage, Is.EqualTo(FarmJobStage.Cleared));
        }

        [Test]
        public void ResumesPaidWithTheLead()
        {
            var everyPlace = Enumerable.Range(FirstPlace, Rooks);
            var job = FarmJob.Resumed(Yard(), new FarmJobProgress(FarmJobStage.Paid, everyPlace));
            Assert.That(job.HasTheLead, Is.True);
        }

        [Test]
        public void RefusesQuarryOutsideTheFarm()
        {
            var stray = new[] { FarmyardStock.QuarryCount };
            Action keeping = () => new FarmJobProgress(FarmJobStage.Culling, stray);
            Assert.Throws<ArgumentException>(keeping);
        }

        [Test]
        public void RefusesAQuarryShotTwice()
        {
            var twice = new[] { FirstPlace, FirstPlace };
            Action keeping = () => new FarmJobProgress(FarmJobStage.Culling, twice);
            Assert.Throws<ArgumentException>(keeping);
        }

        private static Flock Yard()
        {
            var perches = new[] { new WorldPoint(0, 3, 0), new WorldPoint(5, 3, 0) };
            return Flock.Stocked(new[] { new Stocking(QuarryKind.Rook, Rooks, perches) }, Seed);
        }

        private static void Shoot(Flock flock, FarmJob job, int place)
        {
            var struck = flock.All[place];
            struck.Kill();
            job.Killed(struck);
        }
    }
}
