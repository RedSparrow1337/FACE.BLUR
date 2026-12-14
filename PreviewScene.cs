using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FaceblurPreview
{
    static Material Lit(Color c)
    {
        var m = new Material(Shader.Find("Standard"));
        m.color = c;
        return m;
    }

    static GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 scale, Color c)
    {
        var go = GameObject.CreatePrimitive(t);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = Lit(c);
        return go;
    }

    [MenuItem("Faceblur/Create Preview Scene")]
    public static void Create()
    {
        var shader = Shader.Find("Faceblur/Pixelate");
        if (shader == null)
        {
            Debug.LogError("Shader Faceblur/Pixelate not found. Put Faceblur.shader into Assets/Faceblur and wait for compilation.");
            return;
        }

        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // backdrop and a few coloured objects so the mosaic has something to average
        Prim(PrimitiveType.Cube, "Wall", new Vector3(0, 1.5f, 3f), new Vector3(10, 4, 0.2f), new Color(0.35f, 0.38f, 0.33f));
        Prim(PrimitiveType.Cube, "Floor", new Vector3(0, -0.1f, 0), new Vector3(10, 0.2f, 8), new Color(0.25f, 0.22f, 0.2f));
        Prim(PrimitiveType.Cube, "Crate", new Vector3(1.2f, 0.5f, 1.5f), new Vector3(1, 1, 1), new Color(0.6f, 0.4f, 0.2f));
        Prim(PrimitiveType.Cube, "Crate2", new Vector3(-1.4f, 1.2f, 2.5f), new Vector3(1.2f, 0.4f, 0.4f), new Color(0.2f, 0.4f, 0.7f));

        // simple "person"
        Prim(PrimitiveType.Capsule, "Body", new Vector3(0, 0.9f, 0), new Vector3(0.5f, 0.8f, 0.4f), new Color(0.3f, 0.35f, 0.25f));
        var head = Prim(PrimitiveType.Sphere, "Head", new Vector3(0, 1.85f, 0), new Vector3(0.2f, 0.24f, 0.22f), new Color(0.85f, 0.65f, 0.55f));
        Prim(PrimitiveType.Sphere, "Helmet", new Vector3(0, 1.95f, 0), new Vector3(0.25f, 0.18f, 0.26f), new Color(0.2f, 0.25f, 0.2f));

        // the mask: same quad + material as in the game (plugin sets _Diameter = 2 * half-size)
        var mat = new Material(shader);
        mat.SetFloat("_Diameter", 0.24f);
        mat.SetFloat("_BlocksAcross", 6f);
        var mask = GameObject.CreatePrimitive(PrimitiveType.Quad);
        mask.name = "FaceblurMask";
        Object.DestroyImmediate(mask.GetComponent<Collider>());
        mask.transform.position = head.transform.position;
        mask.transform.localScale = Vector3.one * 0.24f;
        mask.GetComponent<Renderer>().sharedMaterial = mat;

        var cam = Camera.main;
        cam.transform.position = new Vector3(0, 1.8f, -2.2f);
        cam.transform.rotation = Quaternion.identity;
        cam.fieldOfView = 60f;

        Selection.activeGameObject = mask;
        Debug.Log("Faceblur preview ready. Open the Game tab. Select FaceblurMask to edit Blocks Across / Diameter in the Inspector. Move Head, Body, Helmet and the mask in the Scene view.");
    }
}
