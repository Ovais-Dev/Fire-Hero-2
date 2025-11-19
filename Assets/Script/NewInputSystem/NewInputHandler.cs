using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class NewInputHandler : MonoBehaviour
{
    Vector2 _move;
    void OnMove(InputValue value) => _move = value.Get<Vector2>();
    void OnJump() => Debug.Log("Jump!");
    // Update is called once per frame
    void Update()
    {
        //if (Keyboard.current.anyKey.wasPressedThisFrame)
        //{
        //    Debug.Log($"Why pressed {Keyboard.current.anyKey.shortDisplayName}");
        //}

    }
}
