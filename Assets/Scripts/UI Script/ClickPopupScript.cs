using UnityEngine;
using UnityEngine.EventSystems;

public class ClickPopupScript : MonoBehaviour, IPointerClickHandler
{
    public GameObject objectYangMuncul;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (PackageManager.Instance.currentState == CourierState.OnLocation && gameObject.name.Equals("AddressPinpoint")) return;

        transform.parent.SetAsLastSibling();

        AddressUIScript addressUI = GetComponentInParent<AddressUIScript>();
        if (addressUI != null)
        {
            addressUI.OpenModal();
            return;
        }

        EventUIScript eventUI = GetComponentInParent<EventUIScript>();
        if (eventUI != null)
        {
            eventUI.OpenModal();
            return;
        }

        if (objectYangMuncul != null) objectYangMuncul.SetActive(true);
        Time.timeScale = 0f;
    }
}
