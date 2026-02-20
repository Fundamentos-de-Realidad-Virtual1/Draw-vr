using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Draw : MonoBehaviour
{
    // ===== VARIABLES PÚBLICAS (Configurables en Inspector) =====
    public InputActionReference drawInput;
    public Transform drawPositionSource;
    public float lineWidth = 0.03f;
    public Material lineMaterial;
    public float distanceThreshold = 0.05f;

    // ===== VARIABLES PRIVADAS =====
    private List<Vector3> currentLinePositions = new List<Vector3>();
    private XRController controller;
    private bool isDrawing = false;
    private LineRenderer currentLine;

    void Start()
    {
        controller = GetComponent<XRController>();
    }

    void Update()
    {
        // Obtener valor del trigger
        float triggerValue = drawInput.action.ReadValue<float>();
        bool isPressed = triggerValue > 0.1f;

        // Si NO está dibujando y presiona → iniciar dibujo
        if (!isDrawing && isPressed)
        {
            StartDrawing();
        }
        // Si está dibujando y suelta → detener dibujo
        else if (isDrawing && !isPressed)
        {
            StopDrawing();
        }
        // Si está dibujando y sigue presionando → actualizar línea
        else if (isDrawing && isPressed)
        {
            UpdateDrawing();
        }
    }

    void StartDrawing()
    {
        isDrawing = true;

        // Crear nuevo GameObject para la línea
        GameObject lineGameObject = new GameObject("Line");
        currentLine = lineGameObject.AddComponent<LineRenderer>();

        currentLine.useWorldSpace = true;

        // Configuración visual
        currentLine.startWidth = lineWidth;
        currentLine.endWidth = lineWidth;
        currentLine.material = lineMaterial;

        currentLinePositions.Clear();

        UpdateLine();
    }

    void UpdateLine()
    {
        currentLinePositions.Add(drawPositionSource.position);

        currentLine.positionCount = currentLinePositions.Count;
        currentLine.SetPositions(currentLinePositions.ToArray());
    }

    void StopDrawing()
    {
        isDrawing = false;
        currentLinePositions.Clear();
        currentLine = null;
    }

    void UpdateDrawing()
    {
        // Verificar que exista línea
        if (currentLine == null || currentLinePositions.Count == 0)
            return;

        Vector3 lastSetPosition = currentLinePositions[currentLinePositions.Count - 1];

        if (Vector3.Distance(lastSetPosition, drawPositionSource.position) > distanceThreshold)
        {
            UpdateLine();
        }
    }
}