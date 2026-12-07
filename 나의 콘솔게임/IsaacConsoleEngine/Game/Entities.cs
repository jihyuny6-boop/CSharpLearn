using IsaacConsoleEngine.Engine;

namespace IsaacConsoleEngine.Game
{
    public class Tear : GameObject
    {
        public float Vx { get; }
        public float Vy { get; }

        public Tear(float x, float y, float vx, float vy)
        {
            X = x;
            Y = y;
            Vx = vx;
            Vy = vy;
            // 이스케이프 문자 \ 표현 적용
            StaticSprite = new Sprite(new[] { "()" }, ConsoleColor.Cyan);
            AddCollider();
        }

        public override void Update(float dt)
        {
            base.Update(dt);
            X += Vx * dt;
            Y += Vy * dt;
        }
    }

    public class Enemy : GameObject
    {
        public int Hp { get; set; } = 3;
        private readonly float _speed = 6.5f;

        public Enemy(float x, float y)
        {
            X = x;
            Y = y;

            // 이스케이프 문자 \ 를 포함한 2프레임 몬스터 스프라이트 애니메이션
            var frame1 = new Sprite(new[]
            {
                "/\\/\\",
                "(oo)",
                " || "
            }, ConsoleColor.Red);

            var frame2 = new Sprite(new[]
            {
                "\\/\\/",
                "(OO)",
                "/  \\"
            }, ConsoleColor.DarkRed);

            Animator = new SpriteAnimator(new List<Sprite> { frame1, frame2 }, 4f);
            AddCollider();
        }

        public void Chase(GameObject target, float dt, int minX, int maxX, int minY, int maxY)
        {
            float dx = target.X - X;
            float dy = target.Y - Y;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            if (dist > 0.01f)
            {
                X += (dx / dist) * _speed * dt;
                Y += (dy / dist) * _speed * dt;
            }

            X = Math.Clamp(X, minX, maxX - Collider!.Width);
            Y = Math.Clamp(Y, minY, maxY - Collider!.Height);
        }
    }

    public class Player : GameObject
    {
        public int Hp { get; set; } = 6;
        public float InvincibleTimer { get; set; }
        private readonly float _speed = 14f;
        private float _fireCooldown;

        public Player(float x, float y)
        {
            X = x;
            Y = y;

            // 이스케이프 문자 \ 를 포함한 아이작 2프레임 걷기 애니메이션
            var idleOrStep1 = new Sprite(new[]
            {
                " /\\ ",
                "(TT)",
                "/||\\"
            }, ConsoleColor.Yellow);

            var step2 = new Sprite(new[]
            {
                " /\\ ",
                "(TT)",
                " || "
            }, ConsoleColor.White);

            Animator = new SpriteAnimator(new List<Sprite> { idleOrStep1, step2 }, 5f);
            AddCollider();
        }

        public void HandleInput(float dt, List<Tear> tears, int minX, int maxX, int minY, int maxY)
        {
            if (InvincibleTimer > 0) InvincibleTimer -= dt;
            if (_fireCooldown > 0) _fireCooldown -= dt;

            float moveX = 0, moveY = 0;
            // GetKey: 누르고 있는 동안 연속 이동
            if (Input.GetKey(ConsoleKey.W)) moveY -= 1;
            if (Input.GetKey(ConsoleKey.S)) moveY += 1;
            if (Input.GetKey(ConsoleKey.A)) moveX -= 1;
            if (Input.GetKey(ConsoleKey.D)) moveX += 1;

            if (moveX != 0 || moveY != 0)
            {
                float len = MathF.Sqrt(moveX * moveX + moveY * moveY);
                X += (moveX / len) * _speed * dt;
                Y += (moveY / len) * _speed * dt;
            }

            X = Math.Clamp(X, minX, maxX - Collider!.Width);
            Y = Math.Clamp(Y, minY, maxY - Collider!.Height);

            // 방향키로 눈물 발사 (GetKeyDown 즉시 발사 또는 GetKey 연사 지원)
            float shootX = 0, shootY = 0;
            if (Input.GetKeyDown(ConsoleKey.UpArrow) || Input.GetKey(ConsoleKey.UpArrow)) shootY = -1;
            else if (Input.GetKeyDown(ConsoleKey.DownArrow) || Input.GetKey(ConsoleKey.DownArrow)) shootY = 1;
            else if (Input.GetKeyDown(ConsoleKey.LeftArrow) || Input.GetKey(ConsoleKey.LeftArrow)) shootX = -1;
            else if (Input.GetKeyDown(ConsoleKey.RightArrow) || Input.GetKey(ConsoleKey.RightArrow)) shootX = 1;

            if ((shootX != 0 || shootY != 0) && _fireCooldown <= 0f)
            {
                _fireCooldown = 0.28f;
                float spawnX = X + (Collider!.Width / 2f) - 0.5f;
                float spawnY = Y + (Collider!.Height / 2f) - 0.5f;
                tears.Add(new Tear(spawnX, spawnY, shootX * 26f, shootY * 26f));
            }
        }
    }
}
