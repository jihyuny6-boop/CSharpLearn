using IsaacConsoleEngine.Engine;

namespace IsaacConsoleEngine.Game
{
    public class TitleScene : IScene
    {
        private Sprite _logo = null!;

        public void Enter()
        {
            // 이스케이프 문자 \ 를 활용한 타이틀 아트워크
            _logo = new Sprite(new[]
            {
                "  /\\    /\\  ",
                " /  \\__/  \\ ",
                "|  (T  T)  |",
                " \\   __   / ",
                "  \\______/  "
            }, ConsoleColor.Yellow);
        }

        public void Update(float dt)
        {
            // Enter 키를 눌렀다 뗄 때(GetKeyUp) 또는 눌렀을 때(GetKeyDown) 씬 전환
            if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
            {
                SceneManager.ChangeScene(new GameScene());
            }
        }

        public void Render(ScreenBuffer buffer)
        {
            int cx = buffer.LogicalWidth / 2;
            _logo.Render(buffer, cx - (_logo.Width / 2), 6);

            buffer.DrawText(cx - 10, 14, "THE BINDING OF ISAAC : CONSOLE", ConsoleColor.White);
            buffer.DrawText(cx - 9, 17, "Move: W A S D  |  Tear: Arrows", ConsoleColor.Gray);
            buffer.DrawText(cx - 8, 20, "[ Press ENTER to Start ]", ConsoleColor.Green);
        }
    }

    public class GameScene : IScene
    {
        private Player _player = null!;
        private readonly List<Enemy> _enemies = new();
        private readonly List<Tear> _tears = new();
        private int _score;
        private int _wave = 1;

        private const int RoomLeft = 2;
        private const int RoomTop = 3;
        private const int RoomRight = 38;
        private const int RoomBottom = 28;

        public void Enter()
        {
            _score = 0;
            _wave = 1;
            _player = new Player(19, 15);
            SpawnWave(_wave);
        }

        private void SpawnWave(int count)
        {
            _enemies.Clear();
            var rand = new Random();
            for (int i = 0; i < count + 2; i++)
            {
                float ex = rand.Next(RoomLeft + 1, RoomRight - 4);
                float ey = rand.Next(RoomTop + 1, RoomBottom - 4);
                if (MathF.Abs(ex - _player.X) < 6 && MathF.Abs(ey - _player.Y) < 6)
                {
                    ex = RoomLeft + 2;
                    ey = RoomTop + 2;
                }
                _enemies.Add(new Enemy(ex, ey));
            }
        }

        public void Update(float dt)
        {
            _player.Update(dt);
            _player.HandleInput(dt, _tears, RoomLeft, RoomRight, RoomTop, RoomBottom);

            // 눈물 업데이트 및 충돌 검사
            for (int i = _tears.Count - 1; i >= 0; i--)
            {
                var tear = _tears[i];
                tear.Update(dt);

                if (tear.X < RoomLeft || tear.X >= RoomRight || tear.Y < RoomTop || tear.Y >= RoomBottom)
                {
                    _tears.RemoveAt(i);
                    continue;
                }

                foreach (var enemy in _enemies)
                {
                    if (enemy.IsActive && tear.Collider!.Intersects(enemy.Collider!))
                    {
                        enemy.Hp--;
                        _tears.RemoveAt(i);
                        if (enemy.Hp <= 0)
                        {
                            enemy.IsActive = false;
                            _score += 100;
                        }
                        break;
                    }
                }
            }

            // 몬스터 추적 및 플레이어 피격 충돌
            foreach (var enemy in _enemies)
            {
                if (!enemy.IsActive) continue;
                enemy.Update(dt);
                enemy.Chase(_player, dt, RoomLeft, RoomRight, RoomTop, RoomBottom);

                if (_player.InvincibleTimer <= 0 && _player.Collider!.Intersects(enemy.Collider!))
                {
                    _player.Hp--;
                    _player.InvincibleTimer = 1.0f;
                    if (_player.Hp <= 0)
                    {
                        SceneManager.LastScore = _score;
                        SceneManager.IsVictory = false;
                        SceneManager.ChangeScene(new ResultScene());
                        return;
                    }
                }
            }

            _enemies.RemoveAll(e => !e.IsActive);

            // 웨이브 클리어 시 다음 웨이브 진입
            if (_enemies.Count == 0)
            {
                _wave++;
                if (_wave > 3)
                {
                    SceneManager.LastScore = _score + (_player.Hp * 50);
                    SceneManager.IsVictory = true;
                    SceneManager.ChangeScene(new ResultScene());
                    return;
                }
                SpawnWave(_wave);
            }
        }

        public void Render(ScreenBuffer buffer)
        {
            // 상단 HUD
            buffer.DrawText(2, 1, $"HP: {new string('♥', Math.Max(0, _player.Hp))}", ConsoleColor.Red);
            buffer.DrawText(16, 1, $"WAVE: {_wave}/3", ConsoleColor.Cyan);
            buffer.DrawText(29, 1, $"SCORE: {_score}", ConsoleColor.Yellow);

            // 방 외벽 렌더링 (정사각형 셀 기준)
            for (int x = RoomLeft - 1; x <= RoomRight; x++)
            {
                buffer.DrawCell(x, RoomTop - 1, "##", ConsoleColor.DarkGray);
                buffer.DrawCell(x, RoomBottom, "##", ConsoleColor.DarkGray);
            }
            for (int y = RoomTop; y < RoomBottom; y++)
            {
                buffer.DrawCell(RoomLeft - 1, y, "##", ConsoleColor.DarkGray);
                buffer.DrawCell(RoomRight, y, "##", ConsoleColor.DarkGray);
            }

            foreach (var tear in _tears) tear.Render(buffer);
            foreach (var enemy in _enemies) enemy.Render(buffer);

            // 무적 시간 깜빡임 표현
            if (_player.InvincibleTimer <= 0 || ((int)(_player.InvincibleTimer * 12) % 2 == 0))
            {
                _player.Render(buffer);
            }
        }
    }

    public class ResultScene : IScene
    {
        public void Enter() { }

        public void Update(float dt)
        {
            // 결과창 -> 다시 게임 씬으로 복귀 (키를 뗐을 때 반응)
            if (Input.GetKeyUp(ConsoleKey.R) || Input.GetKeyUp(ConsoleKey.Enter))
            {
                SceneManager.ChangeScene(new GameScene());
            }
        }

        public void Render(ScreenBuffer buffer)
        {
            int cx = buffer.LogicalWidth / 2;
            string title = SceneManager.IsVictory ? "=== STAGE CLEAR! ===" : "=== YOU DIED ===";
            ConsoleColor color = SceneManager.IsVictory ? ConsoleColor.Green : ConsoleColor.Red;

            buffer.DrawText(cx - (title.Length / 4), 10, title, color);
            buffer.DrawText(cx - 6, 13, $"FINAL SCORE : {SceneManager.LastScore}", ConsoleColor.Yellow);
            buffer.DrawText(cx - 10, 17, "Press & Release [R] or [ENTER] to Restart", ConsoleColor.White);
        }
    }
}
