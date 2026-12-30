using UnityEngine;
using UnityEngine.EventSystems;

// Sits on the full-screen area behind the joystick and jump button. Dragging on
// the right half of the screen turns the camera, with a finger or the mouse.
public class CameraDragArea : MonoBehaviour, IInitializePotentialDragHandler, IDragHandler
{
    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        // Turn right away instead of after the first few pixels
        eventData.useDragThreshold = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Drags that start on a button also end up here
        if (eventData.pointerPressRaycast.gameObject != gameObject)
            return;

        if (eventData.pressPosition.x < Screen.width * 0.5f)
            return;

        Sender.SendParams("CameraDrag", eventData.delta);
    }
}
