using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class Aula3Setup
{
    private const string PrefabsFolder = "Assets/_Project/Prefabs";
    private const string MaterialsFolder = "Assets/_Project/Materials";
    private const string SentinelPrefabPath = PrefabsFolder + "/SentinelaRubra.prefab";
    private const string SentinelMaterialPath = MaterialsFolder + "/SentinelaRubra.mat";
    private const string PatrolGroupName = "Sentinelas_Rubras";
    private const string WaypointGroupName = "Waypoints_Patrulha";

    private static readonly Vector3[] SentinelPositions =
    {
        new Vector3(-18f, 0f, 42f),
        new Vector3(-7f, 0f, 44f),
        new Vector3(7f, 0f, 44f),
        new Vector3(18f, 0f, 42f),
        new Vector3(-12f, 0f, 57f),
        new Vector3(12f, 0f, 57f)
    };

    [MenuItem("BipRPG/Aula 3/Preparar NavMesh do Pátio")]
    public static void PrepararNavMeshDoPatio()
    {
        GameObject patio = FindPatio();
        if (patio == null)
            return;

        Type surfaceType = FindNavMeshSurfaceType();
        if (surfaceType == null)
        {
            Debug.LogError("AI Navigation ainda não está resolvido. Abra Window > Package Manager e instale AI Navigation 2.0.17.");
            return;
        }

        Component surface = patio.GetComponent(surfaceType);
        if (surface == null)
            surface = Undo.AddComponent(patio, surfaceType);

        Undo.RecordObject(surface, "Configurar NavMesh do Pátio");
        if (!TrySetEnumProperty(surface, "collectObjects", "Children") ||
            !TrySetEnumProperty(surface, "useGeometry", "PhysicsColliders"))
        {
            Debug.LogError("A API do NavMeshSurface não expõe as propriedades esperadas de coleta e geometria.");
            return;
        }

        int obstacleCount = 0;
        foreach (Transform child in patio.GetComponentsInChildren<Transform>(true))
        {
            if (!child.name.StartsWith("Caixa_"))
                continue;

            NavMeshObstacle obstacle = child.GetComponent<NavMeshObstacle>();
            if (obstacle == null)
                obstacle = Undo.AddComponent<NavMeshObstacle>(child.gameObject);

            BoxCollider box = child.GetComponent<BoxCollider>();
            Undo.RecordObject(obstacle, "Configurar obstáculo da caixa");
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.carving = true;
            obstacle.carveOnlyStationary = true;
            if (box != null)
                obstacle.size = box.size;
            obstacleCount++;
        }

        MethodInfo buildMethod = surfaceType.GetMethod("BuildNavMesh", BindingFlags.Instance | BindingFlags.Public);
        if (buildMethod == null)
        {
            Debug.LogError("O NavMeshSurface não oferece o método público BuildNavMesh.");
            return;
        }
        buildMethod.Invoke(surface, null);
        EditorSceneManager.MarkSceneDirty(patio.scene);
        Debug.Log($"NavMesh do Pátio gerada; {obstacleCount} caixas configuradas para carving.");
    }

    [MenuItem("BipRPG/Aula 3/Criar Waypoints")]
    public static void CriarWaypoints()
    {
        GameObject patio = FindPatio();
        if (patio == null)
            return;

        Transform group = FindOrCreateChild(patio.transform, WaypointGroupName);
        Vector3[] positions =
        {
            new Vector3(-20f, 0f, 42f),
            new Vector3(20f, 0f, 42f),
            new Vector3(20f, 0f, 58f),
            new Vector3(-20f, 0f, 58f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            Transform waypoint = FindOrCreateChild(group, $"Waypoint_{i + 1:00}");
            waypoint.position = positions[i];
            EditorUtility.SetDirty(waypoint);
        }

        EditorSceneManager.MarkSceneDirty(patio.scene);
        Debug.Log("Quatro waypoints foram criados no Pátio.");
    }

    [MenuItem("BipRPG/Aula 3/Criar Patrulha de Sentinelas")]
    public static void CriarPatrulhaDeSentinelas()
    {
        GameObject patio = FindPatio();
        if (patio == null)
            return;

        int enemyLayer = EnsureLayer("Enemy");
        if (enemyLayer < 0)
        {
            Debug.LogError("Não foi possível criar a layer Enemy. Libere um slot de layer e tente novamente.");
            return;
        }

        Transform waypointsGroup = patio.transform.Find(WaypointGroupName);
        if (waypointsGroup == null || waypointsGroup.childCount == 0)
        {
            Debug.LogError("Crie os waypoints antes de montar a patrulha.");
            return;
        }

        Transform[] waypoints = new Transform[waypointsGroup.childCount];
        for (int i = 0; i < waypoints.Length; i++)
            waypoints[i] = waypointsGroup.GetChild(i);

        GameObject prefab = CreateSentinelPrefab();
        if (prefab == null)
            return;

        Transform patrolGroup = FindOrCreateChild(patio.transform, PatrolGroupName);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Não encontrei um objeto com a tag Player. Configure o Bip primeiro.");
            return;
        }

        for (int i = 0; i < SentinelPositions.Length; i++)
        {
            string sentinelName = $"Sentinela_{i + 1:00}";
            Transform existing = patrolGroup.Find(sentinelName);
            GameObject sentinel;
            if (existing != null)
            {
                sentinel = existing.gameObject;
            }
            else
            {
                sentinel = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                if (sentinel == null)
                {
                    Debug.LogError("Não foi possível instanciar o prefab Sentinela Rubra.");
                    return;
                }
                Undo.RegisterCreatedObjectUndo(sentinel, "Criar " + sentinelName);
                sentinel.transform.SetParent(patrolGroup, true);
                sentinel.name = sentinelName;
            }

            sentinel.transform.position = SentinelPositions[i];
            SetLayerRecursively(sentinel.transform, enemyLayer);
            SentinelAI ai = sentinel.GetComponent<SentinelAI>();
            if (ai == null)
                ai = Undo.AddComponent<SentinelAI>(sentinel);
            ai.player = player.transform;
            ai.patrolPoints = waypoints;
            ai.animator = sentinel.GetComponentInChildren<Animator>();

            NavMeshAgent agent = sentinel.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.speed = ai.patrolSpeed;
                agent.stoppingDistance = ai.stoppingDistance;
            }
        }

        EditorSceneManager.MarkSceneDirty(patio.scene);
        Debug.Log("Patrulha criada com 6 Sentinelas Rubras.");
    }

    private static GameObject FindPatio()
    {
        GameObject patio = Selection.activeGameObject;
        if (patio == null || patio.name != "Zona2_Patio")
            patio = GameObject.Find("Zona2_Patio");

        if (patio == null)
            Debug.LogError("Não encontrei Zona2_Patio. Monte primeiro o greybox da Aula 1.");
        return patio;
    }

    private static Transform FindOrCreateChild(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        if (child != null)
            return child;

        GameObject created = new GameObject(childName);
        Undo.RegisterCreatedObjectUndo(created, "Criar " + childName);
        created.transform.SetParent(parent, false);
        return created.transform;
    }

    private static GameObject CreateSentinelPrefab()
    {
        EnsureFolder(PrefabsFolder);
        EnsureFolder(MaterialsFolder);
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SentinelPrefabPath);
        if (prefab != null)
            return prefab;

        Material material = GetOrCreateSentinelMaterial();
        if (material == null)
            return null;

        GameObject sentinel = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        sentinel.name = "SentinelaRubra";
        sentinel.GetComponent<Renderer>().sharedMaterial = material;

        NavMeshAgent agent = sentinel.AddComponent<NavMeshAgent>();
        agent.speed = 2f;
        agent.angularSpeed = 360f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 1.5f;
        agent.radius = 0.45f;
        agent.height = 2f;
        agent.autoBraking = true;

        SentinelAI ai = sentinel.AddComponent<SentinelAI>();
        ai.patrolSpeed = 2f;
        ai.chaseSpeed = 4f;
        ai.stoppingDistance = 1.5f;
        ai.visionDistance = 10f;
        ai.visionAngle = 110f;
        ai.attackDistance = 2f;
        ai.attackCooldown = 1.5f;
        ai.attackDamage = 10;

        Health health = sentinel.AddComponent<Health>();
        health.maxHealth = 60;
        sentinel.AddComponent<DisableOnDeath>();

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(sentinel, SentinelPrefabPath);
        Object.DestroyImmediate(sentinel);
        return savedPrefab;
    }

    private static Material GetOrCreateSentinelMaterial()
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(SentinelMaterialPath);
        if (material != null)
            return material;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("Não foi possível encontrar um shader para a Sentinela Rubra.");
            return null;
        }

        material = new Material(shader);
        material.name = "SentinelaRubra";
        material.color = new Color(0.75f, 0.06f, 0.08f);
        AssetDatabase.CreateAsset(material, SentinelMaterialPath);
        return material;
    }

    private static int EnsureLayer(string layerName)
    {
        int existing = LayerMask.NameToLayer(layerName);
        if (existing >= 0)
            return existing;

        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets.Length == 0)
            return -1;

        SerializedObject manager = new SerializedObject(assets[0]);
        SerializedProperty layers = manager.FindProperty("layers");
        for (int i = 8; i < layers.arraySize; i++)
        {
            SerializedProperty slot = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(slot.stringValue))
            {
                slot.stringValue = layerName;
                manager.ApplyModifiedProperties();
                return i;
            }
        }
        return -1;
    }

    private static void SetLayerRecursively(Transform root, int layer)
    {
        root.gameObject.layer = layer;
        foreach (Transform child in root)
            SetLayerRecursively(child, layer);
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    private static Type FindNavMeshSurfaceType()
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type surfaceType = assembly.GetType("Unity.AI.Navigation.NavMeshSurface");
            if (surfaceType != null)
                return surfaceType;
        }
        return null;
    }

    private static bool TrySetEnumProperty(Component target, string propertyName, string valueName)
    {
        PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
        if (property == null || !property.PropertyType.IsEnum)
            return false;

        object value = Enum.Parse(property.PropertyType, valueName);
        property.SetValue(target, value);
        return true;
    }
}
