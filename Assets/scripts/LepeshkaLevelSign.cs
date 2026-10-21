using UnityEngine;

public static class LepeshkaLevelSign
{
    public static void Create(Transform parent, string title, string body, Vector3 position, Quaternion facing)
    {
        GameObject sign = new GameObject(title);
        sign.transform.SetParent(parent, false);
        sign.transform.position = position;
        sign.transform.rotation = facing;

        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "Стойка таблички";
        post.transform.SetParent(sign.transform, false);
        post.transform.localPosition = new Vector3(0f, -0.72f, 0f);
        post.transform.localScale = new Vector3(0.12f, 0.72f, 0.12f);
        RemoveCollider(post);
        post.GetComponent<Renderer>().material.color = new Color(0.34f, 0.22f, 0.12f);

        GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "Щит таблички";
        board.transform.SetParent(sign.transform, false);
        board.transform.localScale = new Vector3(3.2f, 1.05f, 0.16f);
        RemoveCollider(board);
        board.GetComponent<Renderer>().material.color = new Color(0.23f, 0.16f, 0.09f);

        GameObject textObject = new GameObject("Надпись");
        // Keep the text outside the scaled board transform. Parenting it to the
        // 3.2 x 1.05 x 0.16 board stretches the mesh and puts it behind the face.
        textObject.transform.SetParent(sign.transform, false);
        // TextMesh's front and horizontal reading direction are opposite the
        // sign's outward normal after a 180-degree board turn.
        textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        textObject.transform.localPosition = new Vector3(0f, 0f, 0.091f);
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = body;
        text.fontSize = 30;
        text.characterSize = 0.065f;
        text.fontStyle = FontStyle.Bold;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(1f, 0.92f, 0.72f);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        MeshRenderer meshRenderer = textObject.GetComponent<MeshRenderer>();
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }

    private static void RemoveCollider(GameObject target)
    {
        Collider collider = target.GetComponent<Collider>();
        if (collider != null)
        {
            Object.Destroy(collider);
        }
    }
}
