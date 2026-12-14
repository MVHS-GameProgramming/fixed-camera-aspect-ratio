using System;
using UnityEngine;


public enum AspectRatios
{
    [InspectorName("1:1 - Square")]
    W1_H1,

    [InspectorName("4:3 - Classic, retro displays")]
    W4_H3,

    [InspectorName("3:4 - Portrait")]
    W3_H4,

    [InspectorName("16:9 - Standard Modern Games")]
    W16_H9,

    [InspectorName("9:16 - Portrait Mobile Games")]
    W9_H16,

    [InspectorName("16:10 - Laptops")]
    W16_H10,

    [InspectorName("21:9 - Ultrawide")]
    W21_H9,

    [InspectorName("3:2 - Tablets")]
    W3_H2
}

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class FixedCameraAspectRatio : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The aspect ratio the camera will maintain, regardless of screen resolution. Unused screen space will appear as black bars.")]
    private AspectRatios m_AspectRatio = AspectRatios.W16_H9;

    private Camera m_Camera;

    private float m_TargetAspectRatio;


    private void OnEnable()
    {
        m_Camera = GetComponent<Camera>();
    }


    private void OnDisable()
    {
        if (m_Camera)
        {
            m_Camera.rect = new Rect(0f, 0f, 1f, 1f);
            m_Camera.ResetAspect();
        }
    }


    public float GetAspectRatio()
    {
        switch (m_AspectRatio)
        {
            case AspectRatios.W1_H1:
                return 1f / 1f;
            case AspectRatios.W4_H3:
                return 4f / 3f;
            case AspectRatios.W3_H4:
                return 3f / 4f;
            case AspectRatios.W16_H9:
                return 16f / 9f;
            case AspectRatios.W9_H16:
                return 9f / 16f;
            case AspectRatios.W16_H10:
                return 16f / 10f;
            case AspectRatios.W21_H9:
                return 21f / 9f;
            case AspectRatios.W3_H2:
                return 3f / 2f;
        }

        return 1f;
    }


    void Update()
    {
        m_TargetAspectRatio = GetAspectRatio();
        SetAspectRatio();
    }


    private void SetAspectRatio()
    {
        if (m_Camera && Screen.height > 0f)
        {
            float screenAspect = (float)Screen.width / (float)Screen.height;

            if (screenAspect > m_TargetAspectRatio)
            {
                float width = m_TargetAspectRatio / screenAspect;
                m_Camera.rect = new Rect((1.0f - width) / 2.0f, 0.0f, width, 1.0f);
            }
            else
            {
                float height = screenAspect / m_TargetAspectRatio;
                m_Camera.rect = new Rect(0.0f, (1.0f - height) / 2.0f, 1.0f, height);
            }

            m_Camera.aspect = m_TargetAspectRatio;
        }
    }

}
