using UnityEngine;

public class ForestGenerator : MonoBehaviour
{
    public int treeCount = 55;
    public float forestRadius = 38f;

    public Material groundMaterial;
    public Material trunkMaterial;
    public Material leavesMaterial;

    void Start()
    {
        GenerateForest();
    }

    void GenerateForest()
    {
        Random.InitState(2026);

        GameObject ground =
            GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        ground.name = "Forest Ground";
        ground.transform.position = new Vector3(0, -0.6f, 0);
        ground.transform.localScale =
            new Vector3(forestRadius * 2, 0.6f, forestRadius * 2);

        ApplyMaterial(ground, groundMaterial);

        for (int i = 0; i < treeCount; i++)
        {
            Vector2 position =
                Random.insideUnitCircle * forestRadius;

            if (position.magnitude < 7f)
                position = position.normalized * 9f;

            CreateTree(new Vector3(position.x, 0, position.y));
        }
    }

    void CreateTree(Vector3 position)
    {
        GameObject tree = new GameObject("Forest Tree");
        tree.transform.position = position;

        float height = Random.Range(4.5f, 8f);

        GameObject trunk =
            GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        trunk.transform.SetParent(tree.transform);
        trunk.transform.localPosition = Vector3.up * height * 0.38f;
        trunk.transform.localScale =
            new Vector3(0.35f, height * 0.42f, 0.35f);

        ApplyMaterial(trunk, trunkMaterial);

        GameObject leaves =
            GameObject.CreatePrimitive(PrimitiveType.Sphere);

        leaves.transform.SetParent(tree.transform);
        leaves.transform.localPosition = Vector3.up * height * 0.95f;
        leaves.transform.localScale = Vector3.one * 2.8f;

        ApplyMaterial(leaves, leavesMaterial);
    }

    void ApplyMaterial(GameObject obj, Material material)
    {
        if (material != null)
            obj.GetComponent<Renderer>().material = material;
    }
}
