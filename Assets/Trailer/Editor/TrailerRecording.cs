// Written with Claude; edited by Ramin: records the trailer shots
using System.IO;
using System.Text;
using UnfitExpress.Trailer;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Tools > Unfit Express > Record Trailer: plays the trailer in PortoTransit and saves Recordings/UnfitExpress_Trailer.mp4.</summary>
[InitializeOnLoad]
public static class TrailerRecording
{
    private const string Flag = "unfit.trailer.record";

    private static RecorderController recorder;
    private static readonly StringBuilder Log = new StringBuilder();
    private static InputSettings.BackgroundBehavior background;
    private static InputSettings.EditorInputBehaviorInPlayMode editorInput;
    private static bool runInBackground;

    static TrailerRecording()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Tools/Unfit Express/Record Trailer")]
    public static void Record()
    {
        if (EditorApplication.isPlaying)
        {
            return;
        }

        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "PortoTransit")
        {
            Debug.LogError("Open PortoTransit before recording the trailer.");
            return;
        }

        SessionState.SetBool(Flag, true);
        // The trailer plays in the open scene, not from the main menu.
        UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene = null;
        EditorApplication.EnterPlaymode();
    }

    private static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Flag, false))
        {
            SessionState.SetBool(Flag, false);
            Begin();
        }
        else if (change == PlayModeStateChange.ExitingPlayMode && recorder != null)
        {
            End();
        }
    }

    private static void Begin()
    {
        Log.Length = 0;
        Application.logMessageReceived += Collect;

        background = InputSystem.settings.backgroundBehavior;
        editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
        runInBackground = Application.runInBackground;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        Application.runInBackground = true;

        var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.name = "Trailer";
        movie.Enabled = true;
        movie.EncoderSettings = new CoreEncoderSettings
        {
            Codec = CoreEncoderSettings.OutputCodec.MP4,
            EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High
        };
        movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 1920, OutputHeight = 1080 };
        movie.CaptureAudio = true;
        Directory.CreateDirectory("Recordings");
        movie.OutputFile = Path.GetFullPath("Recordings/UnfitExpress_Trailer");

        settings.AddRecorderSettings(movie);
        settings.SetRecordModeToManual();
        settings.FrameRate = 30f;
        settings.CapFrameRate = true;

        recorder = new RecorderController(settings);
        recorder.PrepareRecording();
        if (!recorder.StartRecording())
        {
            Debug.LogError("[Trailer] The recorder did not start.");
            EditorApplication.ExitPlaymode();
            return;
        }

        var director = new GameObject("TrailerDirector").AddComponent<TrailerDirector>();
        director.titleFont = FindFont("Bold");
        director.bodyFont = FindFont("Medium") ?? FindFont("Regular");
        EditorApplication.update += Watch;
    }

    private static Font FindFont(string weight)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Font", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path).EndsWith(weight))
            {
                return AssetDatabase.LoadAssetAtPath<Font>(path);
            }
        }

        return null;
    }

    private static void Watch()
    {
        if (TrailerDirector.Finished && EditorApplication.isPlaying)
        {
            EditorApplication.update -= Watch;
            End();
            EditorApplication.ExitPlaymode();
        }
    }

    private static void End()
    {
        EditorApplication.update -= Watch;
        recorder.StopRecording();
        recorder = null;
        InputSystem.settings.backgroundBehavior = background;
        InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
        Application.runInBackground = runInBackground;
        Application.logMessageReceived -= Collect;
        File.WriteAllText("Recordings/trailer_log.txt", Log.ToString());
    }

    private static void Collect(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert || message.StartsWith("[Trailer]"))
        {
            Log.AppendLine(type + ": " + message);
            if (type == LogType.Exception)
            {
                Log.AppendLine(stack);
            }
        }
    }
}
