using UnityEngine;

public class GorillaCharacter : MonoBehaviour
{
    public Color gorillaColor = new Color(0.25f, 0.25f, 0.28f);

    void Start()
    {
        CreateBody();
        CreateHead();
        CreateArms();
    }

    void CreateBody()
    {
        GameObject body = GameObject.CreatePrimitive(
            PrimitiveType.Sphere);

        body.name = "Gorilla Body";
        body.transform.SetParent(transform);
        body.transform.localPosition = new Vector3(0, 1f, 0);
        body.transform.localScale = new Vector3(0.8f, 1f, 0.55f);

        SetColor(body);
    }

    void CreateHead()
    {
        GameObject head = GameObject.CreatePrimitive(
            PrimitiveType.Sphere);

        head.name = "Gorilla Head";
        head.transform.SetParent(transform);
        head.transform.localPosition = new Vector3(0, 1.9f, 0);
        head.transform.localScale = Vector3.one * 0.65f;

        SetColor(head);
    }

    void CreateArms()
    {
        CreateArm(-0.8f);
        CreateArm(0.8f);
    }

    void CreateArm(float side)
    {
        GameObject arm = GameObject.CreatePrimitive(
            PrimitiveType.Capsule);

        arm.name = "Gorilla Arm";
        arm.transform.SetParent(transform);
        arm.transform.localPosition =
            new Vector3(side, 1f, 0.1f);

        arm.transform.localRotation =
            Quaternion.Euler(0, 0, side * 25f);

        arm.transform.localScale =
            new Vector3(0.45f, 0.8f, 0.45f);

        SetColor(arm);
    }

    void SetColor(GameObject obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        renderer.material.color = gorillaColor;
    }
}
