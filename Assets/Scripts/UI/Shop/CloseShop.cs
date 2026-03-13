// Contributor: Sydney Morisoli
using UnityEngine;

public class CloseShop : MonoBehaviour
{
    [SerializeField] private CanvasGroup shopCanvasGroup;
   // [SerializeField] private GameObject minimapCanvas;

    public void ShopClosed()
    {
        shopCanvasGroup.interactable = false;
        shopCanvasGroup.blocksRaycasts = false;
        shopCanvasGroup.alpha = 0f;

     //   minimapCanvas.SetActive(true);

        Time.timeScale = 1f;
    }
}