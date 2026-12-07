using System.Diagnostics;

namespace IsaacConsoleEngine.Engine
{
    public static class Time
    {
        private static readonly Stopwatch _stopwatch = new Stopwatch();
        private static double _lastTime;

        public static float DeltaTime { get; private set; }
        public static float TotalTime { get; private set; }

        public static void Start()
        {
            _stopwatch.Start();
            _lastTime = _stopwatch.Elapsed.TotalSeconds;
        }

        public static void Update()
        {
            double currentTime = _stopwatch.Elapsed.TotalSeconds;
            DeltaTime = (float)(currentTime - _lastTime);
            if (DeltaTime > 0.1f) DeltaTime = 0.1f;
            TotalTime = (float)currentTime;
            _lastTime = currentTime;
        }
    }
}
