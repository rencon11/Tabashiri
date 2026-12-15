using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
#endif

public class FullscreenToggle : MonoBehaviour
{
#if UNITY_EDITOR
    private static EditorWindow fullscreenGameView;
    private const float FallbackToolbarHeight = 21f;

    [InitializeOnLoadMethod]
    private static void RegisterPlayModeHook()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode || state == PlayModeStateChange.EnteredEditMode)
        {
            CloseEditorFullscreen();
        }
    }
#endif

    void Update()
    {
        if (IsFullscreenTogglePressed())
        {
            ToggleFullscreen();
        }
#if UNITY_EDITOR
        else if (fullscreenGameView != null && IsEscapePressed())
        {
            CloseEditorFullscreen();
        }
#endif
    }

    void OnDestroy()
    {
#if UNITY_EDITOR
        CloseEditorFullscreen();
#endif
    }

    private static bool IsFullscreenTogglePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.f11Key.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.F11);
#else
        return false;
#endif
    }

#if UNITY_EDITOR
    private static bool IsEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Escape);
#else
        return false;
#endif
    }
#endif

    private static void ToggleFullscreen()
    {
#if UNITY_EDITOR
        if (fullscreenGameView != null)
        {
            CloseEditorFullscreen();
        }
        else
        {
            OpenEditorFullscreen();
        }
#else
        Screen.fullScreen = !Screen.fullScreen;
#endif
    }

#if UNITY_EDITOR
    private static void OpenEditorFullscreen()
    {
        Type gameViewType = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (gameViewType == null)
        {
            return;
        }

        EditorWindow popup = ScriptableObject.CreateInstance(gameViewType) as EditorWindow;
        if (popup == null)
        {
            return;
        }

        bool toolbarHidden = TryHideToolbar(popup, gameViewType);

        float scale = EditorGUIUtility.pixelsPerPoint;
        if (scale <= 0f)
        {
            scale = 1f;
        }

        float width = Screen.currentResolution.width / scale;
        float height = Screen.currentResolution.height / scale;
        float topOffset = toolbarHidden ? 0f : FallbackToolbarHeight;

        popup.ShowPopup();
        popup.position = new Rect(0f, -topOffset, width, height + topOffset);
        popup.Focus();

        fullscreenGameView = popup;
    }

    private static void CloseEditorFullscreen()
    {
        if (fullscreenGameView != null)
        {
            fullscreenGameView.Close();
            fullscreenGameView = null;
        }
    }

    private static bool TryHideToolbar(EditorWindow gameView, Type gameViewType)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;

        PropertyInfo prop = gameViewType.GetProperty("showToolbar", flags);
        if (prop != null && prop.PropertyType == typeof(bool) && prop.CanWrite)
        {
            prop.SetValue(gameView, false);
            return true;
        }

        FieldInfo field = gameViewType.GetField("m_ShowToolbar", flags);
        if (field != null && field.FieldType == typeof(bool))
        {
            field.SetValue(gameView, false);
            return true;
        }

        return false;
    }
#endif
}
