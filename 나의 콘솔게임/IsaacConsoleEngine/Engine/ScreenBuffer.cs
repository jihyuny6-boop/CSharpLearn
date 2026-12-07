using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace IsaacConsoleEngine.Engine
{
    public class ScreenBuffer
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct Coord
        {
            public short X;
            public short Y;
            public Coord(short x, short y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
        private struct CharInfo
        {
            [FieldOffset(0)] public char UnicodeChar;
            [FieldOffset(2)] public short Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SmallRect
        {
            public short Left;
            public short Top;
            public short Right;
            public short Bottom;
        }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern SafeFileHandle CreateFile(
            string fileName,
            uint fileAccess,
            uint fileShare,
            IntPtr securityAttributes,
            uint creationDisposition,
            int flags,
            IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool WriteConsoleOutputW(
            SafeFileHandle hConsoleOutput,
            CharInfo[] lpBuffer,
            Coord dwBufferSize,
            Coord dwBufferCoord,
            ref SmallRect lpWriteRegion);

        private readonly SafeFileHandle _handle;
        private readonly CharInfo[] _buffer;
        public int LogicalWidth { get; }
        public int LogicalHeight { get; }
        private int RealWidth => LogicalWidth * 2;

        public ScreenBuffer(int logicalWidth, int logicalHeight)
        {
            LogicalWidth = logicalWidth;
            LogicalHeight = logicalHeight;
            _buffer = new CharInfo[RealWidth * LogicalHeight];

            _handle = CreateFile("CONOUT$", 0x40000000, 2, IntPtr.Zero, 3, 0, IntPtr.Zero);

            Console.CursorVisible = false;
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    Console.SetWindowSize(Math.Min(RealWidth, Console.LargestWindowWidth), Math.Min(LogicalHeight, Console.LargestWindowHeight));
                    Console.SetBufferSize(RealWidth, LogicalHeight);
                }
            }
            catch { }
        }

        public void Clear(ConsoleColor bg = ConsoleColor.Black)
        {
            short attr = (short)((int)bg << 4);
            for (int i = 0; i < _buffer.Length; i++)
            {
                _buffer[i].UnicodeChar = ' ';
                _buffer[i].Attributes = attr;
            }
        }

        // 논리 좌표 (x, y)를 가로 2칸(RealWidth)으로 보정하여 정사각형 비율 유지
        public void DrawCell(int x, int y, string twoCharCell, ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
        {
            if (x < 0 || x >= LogicalWidth || y < 0 || y >= LogicalHeight) return;

            char c1 = twoCharCell.Length > 0 ? twoCharCell[0] : ' ';
            char c2 = twoCharCell.Length > 1 ? twoCharCell[1] : ' ';
            short attr = (short)((int)fg | ((int)bg << 4));

            int idx = y * RealWidth + (x * 2);
            _buffer[idx].UnicodeChar = c1;
            _buffer[idx].Attributes = attr;
            _buffer[idx + 1].UnicodeChar = c2;
            _buffer[idx + 1].Attributes = attr;
        }

        public void DrawText(int x, int y, string text, ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
        {
            if (y < 0 || y >= LogicalHeight) return;
            short attr = (short)((int)fg | ((int)bg << 4));
            int startX = x * 2;

            for (int i = 0; i < text.Length; i++)
            {
                int px = startX + i;
                if (px < 0 || px >= RealWidth) continue;
                int idx = y * RealWidth + px;
                _buffer[idx].UnicodeChar = text[i];
                _buffer[idx].Attributes = attr;
            }
        }

        public void Present()
        {
            SmallRect rect = new SmallRect
            {
                Left = 0,
                Top = 0,
                Right = (short)(RealWidth - 1),
                Bottom = (short)(LogicalHeight - 1)
            };
            WriteConsoleOutputW(_handle, _buffer, new Coord((short)RealWidth, (short)LogicalHeight), new Coord(0, 0), ref rect);
        }
    }
}
