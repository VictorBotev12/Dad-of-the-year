using UnityEngine;
using UnityEngine.Tilemaps;
public class TilemapColor : MonoBehaviour
{
    private Tilemap tilemap;
    public float speed = 0.2f;
    void Start()
    {
        tilemap = GetComponent<Tilemap>();
    }
    void Update()
    {
        float hue = Mathf.PingPong(Time.time * speed, 0.5f) + 0.5f;
        Color newColor = Color.HSVToRGB(hue, 1f, 1f);
        tilemap.color = newColor;
    }
}