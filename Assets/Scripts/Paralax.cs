using JetBrains.Annotations;
using UnityEngine;

public class Paralax : MonoBehaviour
{
    [System.Serializable]
    public class ParalaxLayer
    {
        public Transform layer;
        [Range(0, 1)] public float paralaxFactor;
    }
    public ParalaxLayer[] layers;
    public Transform camTransform;
    private Vector3 lastCameraPostiton;
    void Start()
    {
        lastCameraPostiton = camTransform.position;
    }
    void LateUpdate()
    {
        Vector3 cameraDelta = camTransform.position - lastCameraPostiton;

        foreach (ParalaxLayer layer in layers)
        {
            float moveX = cameraDelta.x * layer.paralaxFactor;
            float moveY = cameraDelta.y * layer.paralaxFactor;
            layer.layer.position += new Vector3(moveX, moveY, 0);
            lastCameraPostiton = camTransform.position;
        }
    }
}
