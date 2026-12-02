using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ForestGeneratorEditor : EditorWindow
{
    private const string GeneratedRootName = "GeneratedTrees";

    [SerializeField] private GameObject _treePrefab;
    [SerializeField] private Transform _forestRoot;

    [SerializeField] private float _centerZ = 100f;
    [SerializeField] private float _groundY = 0f;
    [SerializeField] private float _length = 300f;

    [SerializeField] private float _roadWidth = 8f;
    [SerializeField] private float _roadClearance = 6f;
    [SerializeField] private float _forestWidth = 20f;

    [SerializeField] private float _minSpacing = 3f;
    [SerializeField] private float _maxSpacing = 6f;

    [SerializeField] private float _minScale = 0.8f;
    [SerializeField] private float _maxScale = 1.4f;

    [SerializeField] private int _seed = 42;
    [SerializeField] private bool _disableColliders = true;

    [MenuItem("Tools/Cow Mafia/Forest Generator")]
    private static void Open()
    {
        GetWindow<ForestGeneratorEditor>(
            "Forest Generator");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField(
            "References", EditorStyles.boldLabel);

        _treePrefab = (GameObject)EditorGUILayout.ObjectField(
            "Tree Prefab",
            _treePrefab,
            typeof(GameObject),
            false);

        _forestRoot = (Transform)EditorGUILayout.ObjectField(
            "Forest Root",
            _forestRoot,
            typeof(Transform),
            true);

        EditorGUILayout.Space();

        EditorGUILayout.LabelField(
            "Environment", EditorStyles.boldLabel);

        _centerZ = EditorGUILayout.FloatField(
            "Center Z", _centerZ);

        _groundY = EditorGUILayout.FloatField(
            "Ground Y", _groundY);

        _length = Mathf.Clamp(
            EditorGUILayout.FloatField("Length", _length),
            1f, 1000f);

        _roadWidth = Mathf.Max(0f,
            EditorGUILayout.FloatField(
                "Road Width", _roadWidth));

        _roadClearance = Mathf.Max(0f,
            EditorGUILayout.FloatField(
                "Road Clearance", _roadClearance));

        _forestWidth = Mathf.Clamp(
            EditorGUILayout.FloatField(
                "Forest Width", _forestWidth),
            1f, 50f);

        EditorGUILayout.Space();

        EditorGUILayout.LabelField(
            "Distribution", EditorStyles.boldLabel);

        _minSpacing = Mathf.Max(2f,
            EditorGUILayout.FloatField(
                "Min Spacing", _minSpacing));

        _maxSpacing = Mathf.Max(_minSpacing,
            EditorGUILayout.FloatField(
                "Max Spacing", _maxSpacing));

        _minScale = Mathf.Max(0.1f,
            EditorGUILayout.FloatField(
                "Min Scale", _minScale));

        _maxScale = Mathf.Max(_minScale,
            EditorGUILayout.FloatField(
                "Max Scale", _maxScale));

        _seed = EditorGUILayout.IntField("Seed", _seed);

        _disableColliders = EditorGUILayout.Toggle(
            "Disable Colliders", _disableColliders);

        EditorGUILayout.Space();

        using (new EditorGUI.DisabledScope(
                   !CanGenerate()))
        {
            if (GUILayout.Button(
                    "Generate Forest", GUILayout.Height(32)))
            {
                Generate();
            }
        }

        using (new EditorGUI.DisabledScope(
                   !HasValidRoot() ||
                   _forestRoot.Find(GeneratedRootName) == null))
        {
            if (GUILayout.Button("Clear Forest"))
                Clear();
        }
    }

    private bool HasValidRoot()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode &&
               _forestRoot != null &&
               _forestRoot.gameObject.scene.IsValid() &&
               _forestRoot.gameObject.scene.isLoaded;
    }

    private bool CanGenerate()
    {
        return HasValidRoot() &&
               _treePrefab != null &&
               PrefabUtility.IsPartOfPrefabAsset(_treePrefab);
    }

    private void Generate()
    {
        Transform existing =
            _forestRoot.Find(GeneratedRootName);

        if (existing != null &&
            !EditorUtility.DisplayDialog(
                "Regenerate Forest",
                "Replace previously generated trees?",
                "Replace",
                "Cancel"))
        {
            return;
        }

        Undo.IncrementCurrentGroup();

        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Generate Forest");

        if (existing != null)
            Undo.DestroyObjectImmediate(existing.gameObject);

        GameObject generatedRoot =
            new GameObject(GeneratedRootName);

        SceneManager.MoveGameObjectToScene(
            generatedRoot,
            _forestRoot.gameObject.scene);

        generatedRoot.transform.SetParent(
            _forestRoot, false);

        Undo.RegisterCreatedObjectUndo(
            generatedRoot, "Create Forest Root");

        System.Random random = new System.Random(_seed);

        float startZ = _centerZ - _length * 0.5f;
        float endZ = _centerZ + _length * 0.5f;

        float startX = _roadWidth * 0.5f +
                       _roadClearance;

        float endX = startX + _forestWidth;

        int count = 0;

        for (int side = -1; side <= 1; side += 2)
        {
            float x = startX;

            while (x <= endX)
            {
                float z = startZ +
                          Range(random, 0f, _maxSpacing);

                while (z <= endZ)
                {
                    Vector3 position = new Vector3(
                        x * side,
                        _groundY,
                        z);

                    CreateTree(
                        generatedRoot.transform,
                        position,
                        random);

                    count++;

                    z += Range(
                        random, _minSpacing, _maxSpacing);
                }

                x += Range(
                    random, _minSpacing, _maxSpacing);
            }
        }

        Undo.CollapseUndoOperations(group);

        EditorSceneManager.MarkSceneDirty(
            _forestRoot.gameObject.scene);

        Debug.Log(
            $"[ForestGenerator] Generated: {count} trees.");
    }

    private void CreateTree(
        Transform parent,
        Vector3 position,
        System.Random random)
    {
        GameObject tree = (GameObject)
            PrefabUtility.InstantiatePrefab(
                _treePrefab, parent);

        Transform treeTransform = tree.transform;

        treeTransform.position = position;

        treeTransform.rotation = Quaternion.Euler(
            0f,
            Range(random, 0f, 360f),
            0f);

        treeTransform.localScale *= Range(
            random, _minScale, _maxScale);

        PrefabUtility.RecordPrefabInstancePropertyModifications(
            treeTransform);

        if (_disableColliders)
        {
            Collider[] colliders =
                tree.GetComponentsInChildren<Collider>(true);

            foreach (Collider collider in colliders)
            {
                collider.enabled = false;

                PrefabUtility
                    .RecordPrefabInstancePropertyModifications(
                        collider);
            }
        }

        Undo.RegisterCreatedObjectUndo(
            tree, "Create Tree");
    }

    private void Clear()
    {
        Transform generated =
            _forestRoot.Find(GeneratedRootName);

        if (generated == null)
            return;

        if (!EditorUtility.DisplayDialog(
                "Clear Forest",
                "Remove all generated trees?",
                "Clear",
                "Cancel"))
        {
            return;
        }

        Undo.DestroyObjectImmediate(
            generated.gameObject);

        EditorSceneManager.MarkSceneDirty(
            _forestRoot.gameObject.scene);
    }

    private static float Range(
        System.Random random,
        float min,
        float max)
    {
        return min + (max - min) *
            (float)random.NextDouble();
    }
}