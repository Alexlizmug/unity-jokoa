
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

public static class SukaldariBoot
{
    public static bool jokoaMenuTik = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Abiatu()
    {
        SceneManager.sceneLoaded -= EszenaKargatuta;
        SceneManager.sceneLoaded += EszenaKargatuta;
        EszenaKargatuta(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void EszenaKargatuta(Scene scene, LoadSceneMode mode)
    {
        string izena = scene.name == null ? "" : scene.name.ToLowerInvariant();

        if (izena.Contains("jokoa"))
        {
            if (!jokoaMenuTik)
            {
#if UNITY_EDITOR
                try
                {
                    EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/HasieraEszena.unity", new LoadSceneParameters(LoadSceneMode.Single));
                    return;
                }
                catch {}
#else
                try { SceneManager.LoadScene("HasieraEszena"); return; } catch {}
#endif
            }
            else
            {
                jokoaMenuTik = false;
                JokoKudeatzailea jk = Object.FindAnyObjectByType<JokoKudeatzailea>();
                if (jk == null)
                {
                    GameObject go = new GameObject("JokoKudeatzailea_AUTO");
                    go.AddComponent<JokoKudeatzailea>();
                }
            }
            return;
        }

        MenuaKudeatu menu = Object.FindAnyObjectByType<MenuaKudeatu>();
        if (menu == null)
        {
            GameObject go = new GameObject("MenuaKudeatu_AUTO");
            menu = go.AddComponent<MenuaKudeatu>();
        }
        menu.ZiurtatuMenuUI();
    }
}
