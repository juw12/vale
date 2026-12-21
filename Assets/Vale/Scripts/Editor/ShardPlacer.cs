using UnityEditor;
using UnityEngine;
using Vale.Collectibles;

namespace Vale.Editor
{
    /// <summary>
    /// Places five Lumenshard instances around the Vale in a rough pentagon
    /// pattern. Each shard auto-discovers its CollectibleData asset from
    /// Resources/Collectibles and assigns its questId/objectiveId.
    /// Run via menu: <c>Vale &gt; Place Lumenshards</c>.
    /// </summary>
    public static class ShardPlacer
    {
        private const float InnerRadius = 18f;
        private const float OuterRadius = 28f;

        [MenuItem("Vale/Place Lumenshards")]
        public static void Place()
        {
            var root = GameObject.Find("Collectibles");
            if (root == null)
            {
                Debug.LogError("[ValeTool] No 'Collectibles' root. Run 'Vale > Build Vale Scene' first.");
                return;
            }

            // Try to find authored data assets (optional).
            var dataAssets = Resources.LoadAll<CollectibleData>("Collectibles");

            for (int i = 0; i < 5; i++)
            {
                float angle = i * (360f / 5f) * Mathf.Deg2Rad;
                float r = Random.Range(InnerRadius, OuterRadius);
                Vector3 pos = new Vector3(Mathf.Cos(angle) * r, 0f, Mathf.Sin(angle) * r);

                var shard = CreateShard($"Lumenshard_{i + 1}");
                shard.transform.SetParent(root.transform, worldPositionStays: false);
                shard.transform.position = pos;

                var shardScript = shard.GetComponent<Lumenshard>();
                if (shardScript != null)
                {
                    var so = new SerializedObject(shardScript);
                    var dataProp = so.FindProperty("data");
                    if (dataProp != null && i < dataAssets.Length)
                    {
                        dataProp.objectReferenceValue = dataAssets[i];
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            Debug.Log("[ValeTool] ShardPlacer: 5 Lumenshards placed.");
        }

        // Keep the original spherical trigger, pickup logic and point light on the root.
        // The imported FBX is a visual child only. Scale from renderer bounds so a
        // different ModelImporter unit setting cannot change the pickup envelope.
        private static bool TryAttachArt(GameObject shard)
        {
            const string assetPath = "Assets/Vale/Prefabs/Collectibles/Lumen.fbx";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (model == null) return false;
            var art = PrefabUtility.InstantiatePrefab(model, shard.transform) as GameObject;
            if (art == null) return false;
            art.transform.localPosition = Vector3.zero;
            var pieces = art.GetComponentsInChildren<MeshRenderer>();
            if (pieces.Length > 0)
            {
                var extent = pieces[0].bounds;
                foreach (var piece in pieces) extent.Encapsulate(piece.bounds);
                float longest = Mathf.Max(extent.size.x, extent.size.y, extent.size.z);
                if (longest > Mathf.Epsilon)
                {
                    float fit = shard.transform.lossyScale.y / longest;
                    Vector3 offset = art.transform.position - extent.center;
                    art.transform.localScale *= fit;
                    art.transform.position = shard.transform.position + offset * fit;
                    return true;
                }
            }
            Object.DestroyImmediate(art);
            return false;
        }

        private static GameObject CreateShard(string name)
        {
            // A primitive supplies the original trigger and a fallback if art is missing.
            var shard = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Undo.RegisterCreatedObjectUndo(shard, "Create Lumenshard");
            shard.name = name;
            shard.transform.localScale = Vector3.one * 0.4f;

            var r = shard.GetComponent<MeshRenderer>();
            if (r != null && TryAttachArt(shard))
            {
                r.enabled = false;
            }
            else if (r != null)
            {
                r.material.color = new Color(0.5f, 0.9f, 1f);
                r.material.EnableKeyword("_EMISSION");
                r.material.SetColor("_EmissionColor", new Color(0.4f, 0.85f, 1f) * 1.5f);
            }

            // Replace collider with a trigger for interaction raycast + pickup detection.
            var col = shard.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            // Add the actual MonoBehaviour.
            shard.AddComponent<Lumenshard>();

            // Add a soft point light for ambient glow (works in HDRP too).
            var glow = shard.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(0.5f, 0.9f, 1f);
            glow.intensity = 2f;
            glow.range = 3f;

            return shard;
        }
    }
}
