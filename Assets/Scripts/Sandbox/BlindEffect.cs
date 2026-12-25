using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BlindEffect : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float radius = 3f;   // world units
    [SerializeField] private float duration = 3f; // seconds

    private const int Size = 512;
    private const float Hole = 250f; // hole radius in texture pixels

    private RawImage overlay;
    private float timeLeft;

    private void Awake()
    {
        // black square with a see-through circle
        var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp; // black continues past the edges
        tex.filterMode = FilterMode.Point;    // hard edge

        Vector2 mid = Vector2.one * (Size / 2f);
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                tex.SetPixel(x, y, Vector2.Distance(new Vector2(x, y), mid) < Hole
                    ? Color.clear : Color.black);
        tex.Apply();

        var go = new GameObject("BlindCanvas", typeof(Canvas), typeof(RawImage));
        go.transform.SetParent(transform);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1; // below your HUD

        overlay = go.GetComponent<RawImage>();
        overlay.texture = tex;
        overlay.raycastTarget = false;
        overlay.enabled = false;
    }

    public void Blind() => timeLeft = duration;

    private void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame) Blind(); // test key
    }

    private void LateUpdate()
    {
        timeLeft -= Time.deltaTime;
        overlay.enabled = timeLeft > 0f && player != null;
        if (!overlay.enabled) return;

        Camera cam = Camera.main;
        Vector2 p = cam.WorldToScreenPoint(player.position);
        Vector2 edge = cam.WorldToScreenPoint(player.position + cam.transform.up * radius);

        float scale = Hole / Size / Vector2.Distance(p, edge);
        overlay.uvRect = new Rect(0.5f - p.x * scale, 0.5f - p.y * scale,
                                  Screen.width * scale, Screen.height * scale);
    }
}