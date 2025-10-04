using System;
using System.Collections;


public class StaticData
{
    public static Action<Action> Click_LevelButton_Action = delegate { };

    public static Action<Action> FadeEffect = delegate { };

    public static Action<string> LoadSceneAction = delegate { };

    public static Action<bool> IsAuidoEnableDisable = delegate { };

}
