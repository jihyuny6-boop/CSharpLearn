using IsaacConsoleEngine.Engine;
using IsaacConsoleEngine.Game;

namespace IsaacConsoleEngine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = ".NET 9.0 Console Engine - Isaac";
            // 논리 해상도 40x30 (실제 콘솔 폭은 비율 보정으로 80x30)
            var screen = new ScreenBuffer(40, 30);

            Time.Start();
            SceneManager.ChangeScene(new TitleScene());

            while (true)
            {
                Time.Update();
                Input.Update();

                if (Input.GetKeyDown(ConsoleKey.Escape))
                    break;

                SceneManager.CurrentScene?.Update(Time.DeltaTime);

                screen.Clear();
                SceneManager.CurrentScene?.Render(screen);
                screen.Present();

                Thread.Sleep(16); // 약 60 FPS 제한
            }
        }
    }
}
