
using UnityEngine;

public class GorillaCharacter : MonoBehaviour
{
    [Header("Appearance")]
    public Color gorillaColor =
        new Color(0.25f, 0.25f, 0.28f);

    [Header("Cosmetic Anchors")]
    public Transform headAnchor;
    public Transform faceAnchor;
    public Transform backAnchor;
    public Transform handsAnchor;

    void Start()
    {
        CreateBody();
        CreateHead();
        CreateArms();
        CreateEyes();
        CreateAnchors();
    }

    void CreateBody()
    {
        CreatePart(
            "Gorilla Body",
            PrimitiveType.Sphere,
            new Vector3(0, 1f, 0),
            new Vector3(0.8f, 1f, 0.55f)
        );
    }

    void CreateHead()
    {
        CreatePart(
            "Gorilla Head",
            PrimitiveType.Sphere,
            new Vector3(0, 1.9f, 0),
            Vector3.one * 0.65f
        );
    }

    void CreateArms()
    {
        CreateArm(-0.8f);
        CreateArm(0.8f);
    }

    void CreateArm(float side)
    {
        GameObject arm = CreatePart(
            "Gorilla Arm",
            PrimitiveType.Capsule,
            new Vector3(side, 1f, 0.1f),
            new Vector3(0.45f, 0.8f, 0.45f)
        );

        arm.transform.localRotation =
            Quaternion.Euler(0, 0, side * 25f);
    }

    void CreateEyes()
    {
        CreateEye(-0.18f);
        CreateEye(0.18f);
    }

    void CreateEye(float side)
    {
        GameObject eye = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        eye.name = "Gorilla Eye";
        eye.transform.SetParent(transform);

        eye.transform.localPosition =
            new Vector3(side, 1.98f, 0.3f);

        eye.transform.localScale =
            new Vector3(0.12f, 0.12f, 0.08f);

        eye.GetComponent<Renderer>().material.color =
            Color.white;
    }

    GameObject CreatePart(
        string partName,
        PrimitiveType type,
        Vector3 position,
        Vector3 scale
    )
    {
        GameObject part = GameObject.CreatePrimitive(type);

        part.name = partName;
        part.transform.SetParent(transform);
        part.transform.localPosition = position;
        part.transform.localScale = scale;

        Renderer renderer = part.GetComponent<Renderer>();

        if (renderer != null)
            renderer.material.color = gorillaColor;

        return part;
    }

    void CreateAnchors()
    {
        headAnchor = CreateAnchor(
            "Head Anchor",
            new Vector3(0, 2.25f, 0)
        );

        faceAnchor = CreateAnchor(
            "Face Anchor",
            new Vector3(0, 1.95f, 0.35f)
        );

        backAnchor = CreateAnchor(
            "Back Anchor",
            new Vector3(0, 1.2f, -0.35f)
        );

        handsAnchor = CreateAnchor(
            "Hands Anchor",
            new Vector3(0, 0.8f, 0)
        );
    }

    Transform CreateAnchor(string anchorName, Vector3 position)
    {
        GameObject anchor = new GameObject(anchorName);

        anchor.transform.SetParent(transform);
        anchor.transform.localPosition = position;

        return anchor.transform;
    }
}
