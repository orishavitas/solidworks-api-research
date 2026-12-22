using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SwClaudeReview
{
    public class ClaudeTrafficGovernor
    {
        private readonly int _tokenLimitPerMinute;
        private readonly List<TokenUse> _uses = new List<TokenUse>();
        private readonly object _lock = new object();

        public ClaudeTrafficGovernor(int tokenLimitPerMinute)
        {
            _tokenLimitPerMinute = tokenLimitPerMinute;
        }

        public int GetRequiredDelayMilliseconds(DateTime nowUtc, int estimatedTokens)
        {
            lock (_lock)
            {
                Prune(nowUtc);
                int current = _uses.Sum(u => u.EstimatedTokens);
                if (current + estimatedTokens <= _tokenLimitPerMinute)
                    return 0;

                TokenUse oldest = _uses.OrderBy(u => u.TimestampUtc).FirstOrDefault();
                if (oldest == null)
                    return 0;

                DateTime availableAt = oldest.TimestampUtc.AddMinutes(1);
                double ms = (availableAt - nowUtc).TotalMilliseconds;
                return ms > 0 ? (int)Math.Ceiling(ms) : 0;
            }
        }

        public int GetTrackedTokenCount(DateTime nowUtc)
        {
            lock (_lock)
            {
                Prune(nowUtc);
                return _uses.Sum(u => u.EstimatedTokens);
            }
        }

        public void Record(DateTime nowUtc, int estimatedTokens)
        {
            lock (_lock)
            {
                Prune(nowUtc);
                _uses.Add(new TokenUse { TimestampUtc = nowUtc, EstimatedTokens = Math.Max(0, estimatedTokens) });
            }
        }

        public void Reset()
        {
            lock (_lock)
            {
                _uses.Clear();
            }
        }

        public async Task WaitForCapacityAsync(int estimatedTokens)
        {
            int delay = GetRequiredDelayMilliseconds(DateTime.UtcNow, estimatedTokens);
            if (delay > 0)
                await Task.Delay(delay);
        }

        private void Prune(DateTime nowUtc)
        {
            DateTime cutoff = nowUtc.AddMinutes(-1);
            _uses.RemoveAll(u => u.TimestampUtc <= cutoff);
        }

        private class TokenUse
        {
            public DateTime TimestampUtc { get; set; }
            public int EstimatedTokens { get; set; }
        }
    }
}
