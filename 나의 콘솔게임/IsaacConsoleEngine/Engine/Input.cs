using System.Runtime.InteropServices;

namespace IsaacConsoleEngine.Engine
{
    public static class Input
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private static readonly bool[] _currentKeys = new bool[256];
        private static readonly bool[] _previousKeys = new bool[256];

        public static void Update()
        {
            Array.Copy(_currentKeys, _previousKeys, 256);
            for (int i = 0; i < 256; i++)
            {
                _currentKeys[i] = (GetAsyncKeyState(i) & 0x8000) != 0;
            }
        }

        public static bool GetKey(ConsoleKey key) => _currentKeys[(int)key];
        public static bool GetKeyDown(ConsoleKey key) => _currentKeys[(int)key] && !_previousKeys[(int)key];
        public static bool GetKeyUp(ConsoleKey key) => !_currentKeys[(int)key] && _previousKeys[(int)key];
    }
}
