using System;
using System.Collections.Concurrent;

namespace NetFrameworkWebAPI.Infrastructure
{
    public static class DataStore
    {
        private const int HMACRequestsMaxItems = 1000;
        private static ConcurrentDictionary<string, bool> _hmacRequestsLookup = new ConcurrentDictionary<string, bool>();
        private static ConcurrentQueue<string> _hmacRequestsQueue = new ConcurrentQueue<string>();
        private static readonly object _syncLock = new object();

        public static bool HMACRequestExists(string timestamp, string token)
        {
            return _hmacRequestsLookup.ContainsKey(timestamp + token);
        }

        public static void AddHMACRequest(string timestamp, string token)
        {
            lock (_syncLock)
            {
                var key = timestamp + token;
                if (_hmacRequestsLookup.TryAdd(key, true))
                {
                    _hmacRequestsQueue.Enqueue(key);
                }

                if (_hmacRequestsLookup.Count > HMACRequestsMaxItems)
                {
                    if (_hmacRequestsQueue.TryDequeue(out string removedKey))
                    {
                        _hmacRequestsLookup.TryRemove(removedKey, out bool v);
                    }
                }
            }
        }
    }
}