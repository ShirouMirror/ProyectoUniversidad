using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class MainMenuTest
{
    [Test]
    public void Options_ShowsDebugMessage()
    {
        MainMenu menu = new GameObject().AddComponent<MainMenu>();

        LogAssert.Expect(LogType.Log, "Opciones aún no hechas");

        menu.Options();
    }

    [Test]
    public void ExitGame_ShowsDebugMessage()
    {
        MainMenu menu = new GameObject().AddComponent<MainMenu>();

        LogAssert.Expect(LogType.Log, "Salir del juego");

        menu.ExitGame();
    }
}
