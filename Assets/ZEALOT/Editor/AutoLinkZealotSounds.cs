#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class AutoLinkZealotSounds
{
    private const string PrefabPath = "Assets/ZEALOT/Misc/George_Components/Audio Manager.prefab";
    private const string SoundsFolder = "Assets/ZEALOT/Sounds/";

    static AutoLinkZealotSounds()
    {
        EditorApplication.delayCall += FixMissingClips;
    }

    [MenuItem("ZEALOT/Opravit chybejici Audio Clipy v Audio Manageru")]
    public static void FixMissingClips()
    {
        int fixedInPrefab = FixPrefab();
        int fixedInScene = FixOpenScenes();

        if (fixedInPrefab > 0 || fixedInScene > 0)
        {
            AssetDatabase.SaveAssets();
            Debug.Log($"[ZEALOT] Hotovo! Automaticky doplneno {fixedInPrefab} zvuku do Audio Manager.prefab.");
        }
    }

    private static int FixPrefab()
    {
        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
        if (prefabRoot == null) return 0;

        int count = 0;
        try
        {
            AudioManager am = prefabRoot.GetComponent<AudioManager>();
            if (am != null && am.sfxsounds != null)
            {
                for (int i = 0; i < am.sfxsounds.Length; i++)
                {
                    Sounds s = am.sfxsounds[i];
                    if (s == null || string.IsNullOrEmpty(s.name)) continue;

                    if (s.Clip == null)
                    {
                        AudioClip clip = FindClipByName(s.name);
                        if (clip != null)
                        {
                            s.Clip = clip;
                            count++;
                        }
                    }
                }
            }

            if (count > 0)
            {
                EditorUtility.SetDirty(am);
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath);
            }
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        return count;
    }

    private static int FixOpenScenes()
    {
        int count = 0;
        AudioManager[] sceneManagers = Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int m = 0; m < sceneManagers.Length; m++)
        {
            AudioManager am = sceneManagers[m];
            if (am == null || am.sfxsounds == null) continue;

            bool changed = false;
            for (int i = 0; i < am.sfxsounds.Length; i++)
            {
                Sounds s = am.sfxsounds[i];
                if (s == null || string.IsNullOrEmpty(s.name)) continue;

                if (s.Clip == null)
                {
                    AudioClip clip = FindClipByName(s.name);
                    if (clip != null)
                    {
                        s.Clip = clip;
                        changed = true;
                        count++;
                    }
                }
            }

            if (changed)
            {
                EditorUtility.SetDirty(am);
                PrefabUtility.RecordPrefabInstancePropertyModifications(am);
                if (am.gameObject.scene.IsValid())
                {
                    EditorSceneManager.MarkSceneDirty(am.gameObject.scene);
                }
            }
        }
        return count;
    }

    private static AudioClip FindClipByName(string soundName)
    {
        string[] exts = { ".wav", ".mp3", ".ogg" };
        for (int i = 0; i < exts.Length; i++)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundsFolder + soundName + exts[i]);
            if (clip != null) return clip;
        }
        return null;
    }
}
#endif
