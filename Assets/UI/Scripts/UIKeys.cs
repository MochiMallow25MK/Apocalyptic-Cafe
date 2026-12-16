using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// Keys used only by the UI layer (kept separate so we never edit Keys.cs).
public static class UIKeys
{
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    public static bool Pause
    {
        get { Keyboard k = Keyboard.current; return k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame); }
    }

    public static bool Digit(int n)
    {
        Keyboard k = Keyboard.current;
        if (k == null) return false;
        switch (n)
        {
            case 1: return k.digit1Key.wasPressedThisFrame;
            case 2: return k.digit2Key.wasPressedThisFrame;
            case 3: return k.digit3Key.wasPressedThisFrame;
            case 4: return k.digit4Key.wasPressedThisFrame;
            case 5: return k.digit5Key.wasPressedThisFrame;
            case 6: return k.digit6Key.wasPressedThisFrame;
            case 7: return k.digit7Key.wasPressedThisFrame;
        }
        return false;
    }
#else
    public static bool Pause { get { return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P); } }
    public static bool Digit(int n) { return Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0 + n)); }
#endif
}
