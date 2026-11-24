using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;


public class Hyperlink : MonoBehaviour, IPointerClickHandler
{
   public void OnPointerClick(PointerEventData eventData)
   {
      TMP_Text textComponent = GetComponent<TMP_Text>();

      int linkIndex = TMP_TextUtilities.FindIntersectingLink(textComponent, eventData.position, null);
      if (linkIndex != -1)
      {
         TMP_LinkInfo linkInfo = textComponent.textInfo.linkInfo[linkIndex];
         Application.OpenURL(linkInfo.GetLinkID());
      }
   }

}
