using System;
using UnityEngine;

public class BackgroundParallax : MonoBehaviour
{
    [Serializable]
    public class ParallaxLayer
    {
        public string label;
        public Transform target;
        [Range(-0.5f, 1.5f)] public float parallaxX = 0.2f;
        [Range(-0.5f, 1.5f)] public float parallaxY = 0.1f;

        [HideInInspector] public Vector3 startLocalPos;
        [HideInInspector] public bool initialized;
    }

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Layers (from far to near)")]
    [SerializeField] private ParallaxLayer[] layers;

    [Header("Options")]
    [SerializeField] private bool lockY = false;

    private Vector3 _camStartPos;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Start()
    {
        if (cameraTransform == null) return;

        _camStartPos = cameraTransform.position;

        foreach (var layer in layers)
        {
            if (layer.target != null)
            {
                layer.startLocalPos = layer.target.localPosition;
                layer.initialized = true;
            }
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 camDelta = cameraTransform.position - _camStartPos;

        foreach (var layer in layers)
        {
            if (!layer.initialized || layer.target == null) continue;

            float offsetX = camDelta.x * layer.parallaxX;
            float offsetY = lockY ? 0f : camDelta.y * layer.parallaxY;

            // Pertahankan sumbu Z asli tiap layer agar kedalaman 2.5D tetap terjaga
            layer.target.localPosition = new Vector3(
                layer.startLocalPos.x + offsetX,
                layer.startLocalPos.y + offsetY,
                layer.startLocalPos.z
            );
        }
    }
}