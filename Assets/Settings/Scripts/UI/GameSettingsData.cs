using System;
using UnityEngine;

[Serializable]
public class GameSettingsData
{
    // Video Defaults
    public int windowModeIndex = 0; // 0 = Full Screen, 1 = Borderless, 2 = Windowed
    public int resolutionWidth = 1920;
    public int resolutionHeight = 1080;
    public bool vignetteOn = true;
    public bool vsyncOn = true;
    public int fpsLimit = 60;

    // Audio Defaults (0 - 100)
    public float musicVolume = 80f;
    public float mainVolume = 80f;
    public float sfxVolume = 80f;
    public float hostileVolume = 80f;

    // Controls Defaults (ready for your Controls tab later)
    public KeyCode moveUp = KeyCode.W;
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveRight = KeyCode.D;
    public KeyCode moveDown = KeyCode.S;
    public KeyCode abilityTrigger = KeyCode.Space;
    public KeyCode activeItems = KeyCode.E;
    public KeyCode itemShop = KeyCode.B;
    public KeyCode phoneMenu = KeyCode.Tab;
    public KeyCode toggleFpsIndicator = KeyCode.F3;
    public KeyCode toggleHud = KeyCode.H;
}