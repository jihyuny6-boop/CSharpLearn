namespace IsaacConsoleEngine.Engine
{
    public class GameObject
    {
        public float X { get; set; }
        public float Y { get; set; }
        public bool IsActive { get; set; } = true;
        public SpriteAnimator? Animator { get; set; }
        public Sprite? StaticSprite { get; set; }
        public SpriteCollider? Collider { get; private set; }

        public Sprite? ActiveSprite => Animator != null ? Animator.CurrentSprite : StaticSprite;

        public SpriteCollider AddCollider()
        {
            Collider = new SpriteCollider(this);
            return Collider;
        }

        public virtual void Update(float dt)
        {
            Animator?.Update(dt);
        }

        public virtual void Render(ScreenBuffer buffer)
        {
            if (!IsActive) return;
            ActiveSprite?.Render(buffer, (int)MathF.Round(X), (int)MathF.Round(Y));
        }
    }

    // 스프라이트 크기에 자동으로 맞춰지는 AABB 충돌 컴포넌트
    public class SpriteCollider
    {
        public GameObject Owner { get; }
        public float Width => Owner.ActiveSprite?.Width ?? 1;
        public float Height => Owner.ActiveSprite?.Height ?? 1;

        public float Left => Owner.X;
        public float Right => Owner.X + Width;
        public float Top => Owner.Y;
        public float Bottom => Owner.Y + Height;

        public SpriteCollider(GameObject owner)
        {
            Owner = owner;
        }

        public bool Intersects(SpriteCollider other)
        {
            if (!Owner.IsActive || !other.Owner.IsActive) return false;
            return Left < other.Right &&
                   Right > other.Left &&
                   Top < other.Bottom &&
                   Bottom > other.Top;
        }
    }
}
