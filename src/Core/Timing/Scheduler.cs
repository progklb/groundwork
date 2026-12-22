using System;
using System.Collections.Generic;

namespace Groundwork.Timing
{
    /// <summary>
    /// Runs code later, or every so often. It works in game time, so pausing and slow motion just work. What is waiting is code, so
    /// it is not saved.
    /// </summary>
    public sealed class Scheduler
    {
        // In order of when they are due. Those due at the same time stay in the order they were added.
        [NonSerialized] private readonly List<Job> _jobs = new List<Job>();

        /// <summary>The time that has passed in all updates together.</summary>
        public double Now { get; private set; }

        /// <summary>How many jobs are waiting.</summary>
        public int Count => _jobs.Count;

        /// <summary>Runs something once, after a delay. Dispose what comes back to call it off.</summary>
        public IDisposable After(float delay, Action action) => Add(delay, 0f, action);

        /// <summary>Runs something every so often, starting one interval from now, until it is disposed.</summary>
        public IDisposable Every(float interval, Action action)
        {
            if (!(interval > 0f)) throw new ArgumentOutOfRangeException(nameof(interval), interval, "An interval has to be longer than 0.");
            return Add(interval, interval, action);
        }

        /// <summary>
        /// Lets time pass, and runs what has become due, in order. While a job runs, <see cref="Now"/> is the moment it was due, so
        /// what it schedules is exactly on time even after a slow frame.
        /// </summary>
        public void Update(float deltaTime)
        {
            double end = Now + deltaTime;
            while (_jobs.Count > 0 && _jobs[0].Due <= end)
            {
                var job = _jobs[0];
                _jobs.RemoveAt(0);
                Now = Math.Max(Now, job.Due);
                if (job.Interval > 0f)
                {
                    job.Due += job.Interval;
                    Insert(job);
                }
                job.Action();
            }
            Now = end;
        }

        public void Clear() => _jobs.Clear();

        private IDisposable Add(float delay, float interval, Action action)
        {
            if (!(delay >= 0f)) throw new ArgumentOutOfRangeException(nameof(delay), delay, "A delay cannot be shorter than 0.");
            var job = new Job(this, Now + delay, interval, action ?? throw new ArgumentNullException(nameof(action)));
            Insert(job);
            return job;
        }

        private void Insert(Job job)
        {
            int i = _jobs.Count;
            while (i > 0 && _jobs[i - 1].Due > job.Due) i--;
            _jobs.Insert(i, job);
        }

        private sealed class Job : IDisposable
        {
            private readonly Scheduler _scheduler;
            public double Due;
            public readonly float Interval;
            public readonly Action Action;

            public Job(Scheduler scheduler, double due, float interval, Action action) { _scheduler = scheduler; Due = due; Interval = interval; Action = action; }

            public void Dispose() => _scheduler._jobs.Remove(this);
        }
    }
}
