namespace IsaacConsoleEngine.Engine
{
    public class Sprite
    {
        // 각 행은 논리적 가로 길이(1셀 = 2문자) 단위의 문자열 배열
        public string[] Rows { get; }
        public ConsoleColor Color { get; }
        public int Width { get; }
        public int Height => Rows.Length;

        public Sprite(string[] rows, ConsoleColor color = ConsoleColor.White)
        {
            Rows = rows;
            Color = color;
            int maxLen = 0;
            foreach (var r in rows)
            {
                int cellCount = (r.Length + 1) / 2;
                if (cellCount > maxLen) maxLen = cellCount;
            }
            Width = maxLen;
        }

        public void Render(ScreenBuffer buffer, int logicalX, int logicalY)
        {
            for (int row = 0; row < Rows.Length; row++)
            {
                string line = Rows[row];
                for (int col = 0; col < Width; col++)
                {
                    int strIdx = col * 2;
                    if (strIdx >= line.Length) break;

                    string cell = strIdx + 1 < line.Length
                        ? line.Substring(strIdx, 2)
                        : line[strIdx] + " ";

                    if (cell != "  ")
                    {
                        buffer.DrawCell(logicalX + col, logicalY + row, cell, Color);
                    }
                }
            }
        }
    }

    public class SpriteAnimator
    {
        private readonly List<Sprite> _frames;
        private readonly float _frameDuration;
        private float _timer;
        private int _currentIndex;

        public Sprite CurrentSprite => _frames[_currentIndex];

        public SpriteAnimator(List<Sprite> frames, float fps = 6f)
        {
            _frames = frames;
            _frameDuration = 1f / fps;
        }

        public void Update(float dt)
        {
            if (_frames.Count <= 1) return;
            _timer += dt;
            if (_timer >= _frameDuration)
            {
                _timer -= _frameDuration;
                _currentIndex = (_currentIndex + 1) % _frames.Count;
            }
        }
    }
}
