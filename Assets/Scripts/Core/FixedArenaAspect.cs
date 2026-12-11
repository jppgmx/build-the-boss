
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FixedArenaAspect : MonoBehaviour
{
    [Header("Fixed World View")]
    [SerializeField, Min(0.1f)]
    private float targetAspect = 2.35f;

    [SerializeField, Min(0.1f)]
    private float orthographicSize = 7.5f;

    private Camera cam;

    private void OnEnable()
    {
        cam = GetComponent<Camera>();

        cam.orthographic = true;
        cam.orthographicSize = orthographicSize;

        // Força a proporção da projeção,
        // independentemente da janela.
        cam.aspect = targetAspect;
    }

    private void OnDisable()
    {
        if (cam != null)
            cam.ResetAspect();
    }
}
