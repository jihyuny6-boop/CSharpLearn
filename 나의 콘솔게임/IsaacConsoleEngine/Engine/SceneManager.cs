namespace IsaacConsoleEngine.Engine
{
    public interface IScene
    {
        void Enter();
        void Update(float dt);
        void Render(ScreenBuffer buffer);
    }

    public static class SceneManager
    {
        public static IScene? CurrentScene { get; private set; }
        public static int LastScore { get; set; }
        public static bool IsVictory { get; set; }

        public static void ChangeScene(IScene nextScene)
        {
            CurrentScene = nextScene;
            CurrentScene.Enter();
        }
    }
}
