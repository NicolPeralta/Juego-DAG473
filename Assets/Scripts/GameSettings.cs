using UnityEngine;

public static class GameSettings
{
    public enum Difficulty { Facil, Medio, Dificil, Arcade }

    public static Difficulty SelectedDifficulty = Difficulty.Medio;
    public static string GameSceneName = "GameScene";
    public static float GameDuration = 180f;
    public static int TargetCount = 6;
    public static int ConcurrentTargets = 2;
    public static float TiempoVisible = 3f;
    public static float TiempoEntreObjetos = 2f;
    public static float VelocidadMovimiento = 5f;

    public static int ArcadeChildren = 3, ArcadeShotsPerSecond = 2, ArcadeProjectileSpeed = 35;
    public static int ArcadeMovementSpeed = 6, ArcadeRounds = 3;
    public static float ArcadeVisibleTime = 3f, ArcadeInterval = 1f;
    public static bool IsArcade => SelectedDifficulty == Difficulty.Arcade;
    public static bool ArcadeInfinite = false;
    public static string DifficultyName => SelectedDifficulty == Difficulty.Facil ? "Fácil"
        : SelectedDifficulty == Difficulty.Medio ? "Medio"
        : SelectedDifficulty == Difficulty.Dificil ? "Difícil" : ArcadeInfinite ? "Arcade infinito" : "Arcade";

    public static void ApplyDifficulty(Difficulty d)
    {
        SelectedDifficulty = d;
        switch (d)
        {
            case Difficulty.Facil:
                GameDuration = 300f;      
                TargetCount = 3;
                ConcurrentTargets = 1;
                TiempoVisible = 4f;
                TiempoEntreObjetos = 2f;
                VelocidadMovimiento = 4f;
                break;
            case Difficulty.Medio:
                GameDuration = 300f;   
                TargetCount = 6;
                ConcurrentTargets = 2;
                TiempoVisible = 3.5f;
                TiempoEntreObjetos = 1.25f;
                VelocidadMovimiento = 6f;
                break;
            case Difficulty.Dificil:
                GameDuration = 300f;    
                TargetCount = 6;
                ConcurrentTargets = 3;
                TiempoVisible = 2.5f;
                TiempoEntreObjetos = .85f;
                VelocidadMovimiento = 10.5f;
                break;
            case Difficulty.Arcade:
                TargetCount = 6;
                ConcurrentTargets = Mathf.Clamp(ArcadeChildren, 1, 6);
                TiempoVisible = Mathf.Clamp(ArcadeVisibleTime, .5f, 6f);
                TiempoEntreObjetos = Mathf.Clamp(ArcadeInterval, .25f, 3f);
                VelocidadMovimiento = Mathf.Clamp(ArcadeMovementSpeed, 2, 12);
                break;
        }
    }
}
