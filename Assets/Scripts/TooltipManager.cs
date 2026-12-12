using System;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEditor.PlayerSettings;

public class TooltipManager : MonoBehaviour
{
    [SerializeField] private GameObject tooltipPrefab;
    [SerializeField] private TMP_Text tooltipLabel;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private int maxDistance = 100;

    [SerializeField] private Vector2 pointerOffset = new Vector2(14f, -14f);

    private GameObject currentHoverObject;

    private void Start()
    {
        HideTooltip();

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        Vector2 pointerPosition = Input.mousePosition;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            HideTooltip();
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(pointerPosition);
        if(Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            GameObject hitObject = hit.collider.gameObject;

            if(hitObject != currentHoverObject)
            {
                currentHoverObject = hitObject;
                bool canShowTooltip = Enum.TryParse(hitObject.tag, out AssetTag assetTag);
                if(canShowTooltip) ShowTooltip(hitObject.tag);
            }

            UpdateTooltipPositon(pointerPosition);
        }
        else
        {
            HideTooltip();
        }
    }

    private void ShowTooltip(string text)
    {
        tooltipLabel.text = text;
        tooltipPrefab.SetActive(true);
    }
    private void HideTooltip()
    {
        currentHoverObject = null;
        tooltipPrefab.SetActive(false);
    }

    private void UpdateTooltipPositon(Vector2 pointerPosition)
    {
        Vector2 tooltipPositon = pointerPosition + pointerOffset;

        RectTransform tooltipRect = tooltipPrefab.GetComponent<RectTransform>();
        Vector2 tooltipSize = tooltipRect.sizeDelta;

        float minX = 8f;
        float maxX = Mathf.Max(minX, Screen.width - tooltipSize.x - 8f);
        float minY = tooltipSize.y + 8f;
        float maxY = Mathf.Max(minY, Screen.height - 8f);

        tooltipPositon.x = Mathf.Clamp(tooltipPositon.x, minX, maxX);
        tooltipPositon.y = Mathf.Clamp(tooltipPositon.y, minY, maxY);

        tooltipRect.pivot = new Vector2(0f, 1f);
        tooltipRect.position = tooltipPositon;
    }

    private enum AssetTag
    {
        Factory,
        Machine
    }
}
