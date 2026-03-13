using UnityEngine;

/// <summary>
/// Michael Halpin
/// </summary>
public class MinimapFollow : MonoBehaviour
{
    [SerializeField] private Transform icon;

    [SerializeField] private float iconHeight = 29f;
    [SerializeField] private bool followPosition = true;


    private void LateUpdate()
    {
        if (!icon) return;

        if (followPosition)
        {
            Vector3 pos = transform.position;
            pos.y = iconHeight;
            icon.position = pos;
        }
    }

    public void HideIcon()
    {
        if (icon)
        {
            icon.gameObject.SetActive(false);
        }
    }

    public void ShowIcon()
    {
        if (icon)
        {
            icon.gameObject.SetActive(true);
        }
    }
}