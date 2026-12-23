using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Multi-touch: every finger has its own number (fingerId). Each finger remembers its own player and starting point,
// so two players can swipe at the same time. Input.mousePosition can't do this, with two fingers it is one point in between them.
public class TouchInput : MonoBehaviour
{
    private class Swipe
    {
        public PlayerController player;     // Nobody, if the finger started on a button
        public Vector2 start;
        public Vector2 last;
    }

    private const int mouse = -1;

    public PlayerController player1;
    public PlayerController player2;
    public GameController gameController;

    private Dictionary<int, Swipe> swipes = new Dictionary<int, Swipe>();
    private List<int> lifted = new List<int>();
    private List<RaycastResult> underFinger = new List<RaycastResult>();

    void Awake()
    {
        Input.multiTouchEnabled = true;
        // Otherwise fingers also count as the mouse
        Input.simulateMouseWithTouches = false;
    }

    void Update()
    {
        // Don't trust the touch phases alone: in a browser "Began" can repeat, and "Ended" can go missing when two fingers lift together.
        // A finger we don't know yet is new, and a finger that is gone has been lifted.
        lifted.Clear();
        lifted.AddRange(swipes.Keys);
        lifted.Remove(mouse);

        foreach (Touch touch in Input.touches)
        {
            if (touch.phase == TouchPhase.Canceled)
            {
                swipes.Remove(touch.fingerId);
                lifted.Remove(touch.fingerId);
                continue;
            }

            bool ended = touch.phase == TouchPhase.Ended;
            if (!swipes.ContainsKey(touch.fingerId))
            {
                if (ended) continue;
                FingerDown(touch.fingerId, touch.position);
            }
            swipes[touch.fingerId].last = touch.position;
            if (!ended) lifted.Remove(touch.fingerId);
        }

        foreach (int finger in lifted) FingerUp(finger, swipes[finger].last);

        if (Input.GetMouseButtonDown(0)) FingerDown(mouse, Input.mousePosition);
        if (Input.GetMouseButtonUp(0)) FingerUp(mouse, Input.mousePosition);
    }

    void FingerDown(int finger, Vector2 position)
    {
        Swipe swipe = new Swipe { start = position, last = position };
        swipes[finger] = swipe;

        if (OnButton(position)) return;
        if (gameController.finished) gameController.Restart();
        if (gameController.finished || gameController.pausing) return;

        // The bottom half is for player 1, the top half for player 2. Against the computer the whole screen is yours
        bool top = position.y > Screen.height / 2f && !Match.computer;
        swipe.player = top ? player2 : player1;
    }

    void FingerUp(int finger, Vector2 position)
    {
        Swipe swipe;
        if (!swipes.TryGetValue(finger, out swipe)) return;
        swipes.Remove(finger);
        if (!swipe.player || gameController.pausing || gameController.finished) return;

        // Measured in screen heights, with the width of a phone screen, so every screen shape shoots the same
        Vector2 moved = (position - swipe.start) / Screen.height;
        moved.x *= 960f / 564f;
        swipe.player.Shoot(moved * Match.ShootStyle);
    }

    bool OnButton(Vector2 position)
    {
        PointerEventData pointer = new PointerEventData(EventSystem.current) { position = position };
        EventSystem.current.RaycastAll(pointer, underFinger);
        foreach (RaycastResult result in underFinger)
        {
            if (result.gameObject.GetComponentInParent<Selectable>()) return true;
        }
        return false;
    }
}
