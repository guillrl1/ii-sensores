using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Menú Práctica: genera el Animator y las dos escenas, y compila la APK.
// Usa el personaje "Female Warrior Assassin" si está importado; si no, el Footman de prácticas anteriores.
public static class ConstructorPractica
{
    const string EscenaSensores = "Assets/Scenes/Sensores.unity";
    const string EscenaPersonaje = "Assets/Scenes/Personaje.unity";
    const string CarpetaFootman = "Assets/Mini Legion Footman PBR HP Polyart";

    [MenuItem("Práctica/1. Crear escenas")]
    public static void CrearEscenas()
    {
        Directory.CreateDirectory("Assets/Generado");
        CrearEscenaSensores();
        CrearEscenaPersonaje();
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(EscenaSensores, true),
            new EditorBuildSettingsScene(EscenaPersonaje, true)
        };
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Práctica/2. Compilar APK")]
    public static void CompilarApk()
    {
        Directory.CreateDirectory("Build");
        var informe = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Build/Practica_Sensores.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("APK: " + informe.summary.result);
        if (Application.isBatchMode) EditorApplication.Exit(informe.summary.totalErrors == 0 ? 0 : 1);
    }

    // ---------------- Escena 1: sensores ----------------
    static void CrearEscenaSensores()
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.08f, 0.1f, 0.15f);
        new GameObject("Localizacion").AddComponent<Localizacion>();
        new GameObject("Sensores").AddComponent<Sensores>().texto = CrearUI("Ver personaje", 42);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), EscenaSensores);
    }

    // ---------------- Escena 2: personaje ----------------
    static void CrearEscenaPersonaje()
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        Camera.main.transform.SetPositionAndRotation(new Vector3(0f, 4.5f, -5f), Quaternion.Euler(36f, 0f, 0f));
        new GameObject("Localizacion").AddComponent<Localizacion>();

        GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
        suelo.name = "Suelo";
        suelo.transform.localScale = Vector3.one * 50f;
        suelo.GetComponent<Renderer>().sharedMaterial = MaterialSuelo();

        string carpeta = CarpetaPersonaje();
        GameObject raiz = new GameObject("Personaje");
        GameObject modelo = (GameObject)PrefabUtility.InstantiatePrefab(PrefabPersonaje(carpeta), raiz.transform);
        modelo.transform.localPosition = Vector3.zero;
        modelo.transform.localRotation = Quaternion.identity;
        Animator animador = modelo.GetComponentInChildren<Animator>();
        animador.runtimeAnimatorController = CrearAnimator(carpeta);
        animador.applyRootMotion = false;

        Personaje p = raiz.AddComponent<Personaje>();
        p.texto = CrearUI("Ver sensores", 36);
        // Rango aproximado del Campus de Anchieta (ESIT). Se cambia en el Inspector.
        p.latitudMin = 28.480f;
        p.latitudMax = 28.485f;
        p.longitudMin = -16.325f;
        p.longitudMax = -16.318f;

        Camera.main.gameObject.AddComponent<CamaraSeguir>().objetivo = raiz.transform;
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), EscenaPersonaje);
    }

    static Material MaterialSuelo()
    {
        const string ruta = "Assets/Generado/Suelo.png";
        Texture2D t = new Texture2D(2, 2);
        Color a = new Color(0.35f, 0.5f, 0.3f), b = new Color(0.3f, 0.43f, 0.26f);
        t.SetPixels(new[] { a, b, b, a });
        File.WriteAllBytes(ruta, t.EncodeToPNG());
        AssetDatabase.ImportAsset(ruta);
        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(ruta);
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();

        Material m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        m.mainTextureScale = Vector2.one * 125f;
        m.SetFloat("_Smoothness", 0f);
        AssetDatabase.CreateAsset(m, "Assets/Generado/Suelo.mat");
        return m;
    }

    // ---------------- Animator ----------------
    static AnimatorController CrearAnimator(string carpeta)
    {
        AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath("Assets/Generado/Personaje.controller");
        c.AddParameter("X", AnimatorControllerParameterType.Float);
        c.AddParameter("Z", AnimatorControllerParameterType.Float);
        c.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Death", AnimatorControllerParameterType.Bool);

        // Estado de movimiento: Idle en el centro y una carrera por cada dirección
        AnimatorState movimiento = c.CreateBlendTreeInController("Movimiento", out BlendTree arbol);
        arbol.blendType = BlendTreeType.FreeformDirectional2D;
        arbol.blendParameter = "X";
        arbol.blendParameterY = "Z";
        const float d = 0.7071f;
        arbol.AddChild(Clip(carpeta, "Idle"), Vector2.zero);
        arbol.AddChild(Clip(carpeta, "RunForward", "Run"), new Vector2(0f, 1f));
        arbol.AddChild(Clip(carpeta, "RunBackward", "Run"), new Vector2(0f, -1f));
        arbol.AddChild(Clip(carpeta, "RunLeft", "Run"), new Vector2(-1f, 0f));
        arbol.AddChild(Clip(carpeta, "RunRight", "Run"), new Vector2(1f, 0f));
        arbol.AddChild(Clip(carpeta, "RunForwardLeft", "Run"), new Vector2(-d, d));
        arbol.AddChild(Clip(carpeta, "RunForwardRight", "Run"), new Vector2(d, d));
        arbol.AddChild(Clip(carpeta, "RunBackwardLeft", "Run"), new Vector2(-d, -d));
        arbol.AddChild(Clip(carpeta, "RunBackwardRight", "Run"), new Vector2(d, -d));

        AnimatorStateMachine maquina = c.layers[0].stateMachine;
        maquina.defaultState = movimiento;

        // Attack y Jump: un solo disparo y, al terminar, vuelta al movimiento
        foreach (string accion in new[] { "Attack", "Jump" })
        {
            AnimatorState estado = maquina.AddState(accion);
            estado.motion = Clip(carpeta, accion, accion == "Attack" ? "Attack01" : "Victory");
            Transicion(movimiento, estado).AddCondition(AnimatorConditionMode.If, 0f, accion);
            AnimatorStateTransition vuelta = Transicion(estado, movimiento);
            vuelta.hasExitTime = true;
            vuelta.exitTime = 0.9f;
        }

        // Death: desde cualquier estado mientras esté fuera del rango; al volver, Idle
        AnimatorState muerte = maquina.AddState("Death");
        muerte.motion = Clip(carpeta, "Death");
        AnimatorStateTransition morir = maquina.AddAnyStateTransition(muerte);
        morir.canTransitionToSelf = false;
        morir.duration = 0.1f;
        morir.AddCondition(AnimatorConditionMode.If, 0f, "Death");
        Transicion(muerte, movimiento).AddCondition(AnimatorConditionMode.IfNot, 0f, "Death");
        return c;
    }

    static AnimatorStateTransition Transicion(AnimatorState desde, AnimatorState hasta)
    {
        AnimatorStateTransition t = desde.AddTransition(hasta);
        t.hasExitTime = false;
        t.duration = 0.1f;
        return t;
    }

    // ---------------- Búsqueda del personaje y sus animaciones ----------------
    static string CarpetaPersonaje()
    {
        // RunForwardLeft solo existe en el paquete Female Warrior Assassin
        string ruta = AssetDatabase.FindAssets("RunForwardLeft", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault();
        return ruta == null ? CarpetaFootman : string.Join("/", ruta.Split('/').Take(2));
    }

    static GameObject PrefabPersonaje(string carpeta)
    {
        if (carpeta == CarpetaFootman)
            return AssetDatabase.LoadAssetAtPath<GameObject>(CarpetaFootman + "/Prefabs/FootmanHP.prefab");
        return AssetDatabase.FindAssets("t:Prefab", new[] { carpeta })
            .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g)))
            .First(p => p.GetComponentInChildren<Animator>() && p.GetComponentInChildren<SkinnedMeshRenderer>());
    }

    // Busca la animación por el nombre del clip o del archivo (p. ej. "Footman_Idle.fbx")
    static AnimationClip Clip(string carpeta, params string[] nombres)
    {
        foreach (string nombre in nombres)
            foreach (string guid in AssetDatabase.FindAssets("t:AnimationClip", new[] { carpeta }))
            {
                string ruta = AssetDatabase.GUIDToAssetPath(guid);
                string archivo = Path.GetFileNameWithoutExtension(ruta);
                foreach (AnimationClip clip in AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<AnimationClip>())
                    if (!clip.name.StartsWith("__preview") && (Coincide(clip.name, nombre) || Coincide(archivo, nombre)))
                        return clip;
            }
        throw new System.Exception("No se encuentra la animación " + nombres[0]);
    }

    static bool Coincide(string texto, string nombre)
    {
        return texto.Split('_', '|', '@', ' ').Last().ToLower() == nombre.ToLower();
    }

    // ---------------- UI ----------------
    static Text CrearUI(string textoBoton, int tamano)
    {
        GameObject canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escala = canvas.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920f, 1080f);
        escala.matchWidthOrHeight = 1f;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        Text valores = CrearTexto("Valores", canvas.transform, "", tamano, TextAnchor.UpperLeft);
        valores.rectTransform.offsetMin = new Vector2(120f, 30f);
        valores.rectTransform.offsetMax = new Vector2(-40f, -30f);

        GameObject boton = new GameObject("Boton", typeof(Image), typeof(Button), typeof(CambiarEscena));
        boton.transform.SetParent(canvas.transform, false);
        RectTransform r = boton.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = r.pivot = Vector2.one;
        r.anchoredPosition = new Vector2(-60f, -40f);
        r.sizeDelta = new Vector2(360f, 110f);
        boton.GetComponent<Image>().color = new Color(0.15f, 0.4f, 0.75f);
        UnityEventTools.AddPersistentListener(boton.GetComponent<Button>().onClick, boton.GetComponent<CambiarEscena>().Cambiar);
        CrearTexto("Texto", boton.transform, textoBoton, 40, TextAnchor.MiddleCenter);
        return valores;
    }

    static Text CrearTexto(string nombre, Transform padre, string contenido, int tamano, TextAnchor alineacion)
    {
        Text t = new GameObject(nombre).AddComponent<Text>();
        t.transform.SetParent(padre, false);
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = contenido;
        t.fontSize = tamano;
        t.alignment = alineacion;
        t.color = Color.white;
        t.raycastTarget = false;
        t.rectTransform.anchorMin = Vector2.zero;
        t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
        return t;
    }
}
